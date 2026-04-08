using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Mango.MessageBus;
using Mango.Services.ShoppingCartAPI.Data;
using Mango.Services.ShoppingCartAPI.Models;
using Mango.Services.ShoppingCartAPI.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection.PortableExecutable;

namespace Mango.Services.ShoppingCartAPI.Controllers
{
    [Route("api/cart")]
    [ApiController]
    public class CartApiController : ControllerBase
    {
        private ResponseDto _response;
        private IMapper _mapper;
        private readonly AppDbContext _db;
        private IProductService _productService;
        private ICouponService _couponService;
        private IConfiguration _configuration;
        private readonly ImessageBus _messageBus;
        public CartApiController(IMapper mapper, AppDbContext db, IProductService productService, ICouponService couponService,ImessageBus messageBus,IConfiguration configuration)
        {
            _db = db;
            _response = new ResponseDto();
            _mapper = mapper;
            _productService = productService;
            _couponService = couponService;
            _messageBus = messageBus;
            _configuration = configuration;
        }

        [HttpGet("GetCart/{userId}")]
        public async Task<ResponseDto> GetCart(string userId)
        {
            try
            {
                CartDto cart = new()
                {
                    CartHeader = _mapper.Map<CartHeaderDto>(_db.CartHeaders.First(u => u.UserId == userId))
                };
                cart.CartDetails = _mapper.Map<IEnumerable<CartDetailsDto>>(_db.CartDetails.
                    Where(u => u.CartHeaderId == cart.CartHeader.CartHeaderId));

                IEnumerable<ProductDto> productDtos = await _productService.GetProducts();


                foreach (var item in cart.CartDetails)
                {
                    item.Product = productDtos.FirstOrDefault(c => c.ProductId == item.ProductId);
                    if (item.Product is not null)
                        cart.CartHeader.CartTotal += (item.Count * item.Product!.Price);
                }
                //Apply Coupon
                if(!string.IsNullOrEmpty(cart.CartHeader.CouponCode))
                {
                    CouponDto coupon= await _couponService.GetCoupon(cart.CartHeader.CouponCode!);
                    if(coupon is not null && cart.CartHeader.CartTotal>= coupon.MinAmount)
                    {
                        cart.CartHeader.CartTotal -= coupon.DiscountAmount;
                        cart.CartHeader.Discount = coupon.DiscountAmount;
                    }
                }

                _response.Result = cart;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpPost("CartUpsert")]
        public async Task<ResponseDto> CartUpsert(CartDto cartDto)
        {
            try
            {
                var cartHeaderFrmDB = await _db.CartHeaders.FirstOrDefaultAsync(c => c.UserId == cartDto.CartHeader.UserId);
                if (cartHeaderFrmDB == null)
                {
                    CartHeader cartHeader = _mapper.Map<CartHeader>(cartDto.CartHeader);
                    _db.CartHeaders.Add(cartHeader);
                    await _db.SaveChangesAsync();
                    cartDto.CartHeader.CartHeaderId = cartHeader.CartHeaderId;
                    //Why First It should be each cart details
                    cartDto.CartDetails!.First().CartHeaderId = cartHeader.CartHeaderId;
                    _db.CartDetails.Add(_mapper.Map<CartDetails>(cartDto.CartDetails!.First()));
                    await _db.SaveChangesAsync();
                }
                else
                {
                    // Why only for first product
                    var cartDetailsFrmDB = await _db.CartDetails.AsNoTracking().FirstOrDefaultAsync(
                        u => u.ProductId == cartDto.CartDetails!.First().ProductId && u.CartHeaderId == cartHeaderFrmDB.CartHeaderId);

                    if (cartDetailsFrmDB == null)
                    {
                        cartDto.CartDetails!.First().CartHeaderId = cartHeaderFrmDB.CartHeaderId;
                        _db.CartDetails.Add(_mapper.Map<CartDetails>(cartDto.CartDetails!.First()));
                        await _db.SaveChangesAsync();
                    }
                    else
                    {
                        cartDto.CartDetails!.First().Count += cartDetailsFrmDB.Count;
                        cartDto.CartDetails!.First().CartHeaderId = cartDetailsFrmDB.CartHeaderId;
                        cartDto.CartDetails!.First().CartDetailsId = cartDetailsFrmDB.CartDetailsId;
                        _db.CartDetails.Update(_mapper.Map<CartDetails>(cartDto.CartDetails!.First()));
                        await _db.SaveChangesAsync();
                    }
                }
                _response.Result = cartDto;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpPost("ApplyCoupon")]
        public async Task<object> ApplyCoupon([FromBody]CartDto cartDto)
        {
            try
            {
                var cartFrmDB = await _db.CartHeaders.FirstOrDefaultAsync(c => c.UserId == cartDto.CartHeader.UserId);
                cartFrmDB!.CouponCode = cartDto.CartHeader.CouponCode;
                _db.CartHeaders.Update(cartFrmDB);
                await _db.SaveChangesAsync();
                _response.Result = true;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }




        [HttpPost("EmailCartRequest")]
        public async Task<object> EmailCartRequest([FromBody] CartDto cartDto)
        {
            try
            {
                await _messageBus.PublicMessage(cartDto, _configuration.GetValue<string>("TopicAndQueueName:EmailShoppingCartQueue")!);
                _response.Result = true;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }



        [HttpPost("RemoveCoupon")]
        public async Task<object> RemoveCoupon([FromBody] CartDto cartDto)
        {
            try
            {
                var cartFrmDB = await _db.CartHeaders.FirstOrDefaultAsync(c => c.UserId == cartDto.CartHeader.UserId);
                cartFrmDB!.CouponCode = "";
                _db.CartHeaders.Update(cartFrmDB);
                await _db.SaveChangesAsync();
                _response.Result = true;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpPost("RemoveCart")]
        public async Task<ResponseDto> RemoveCart([FromBody]int  cartDetaildId)
        {
            try
            {
                var cartHeaderFrmDB = _db.CartDetails.FirstOrDefault(c => c.CartDetailsId == cartDetaildId);
                var totalCountOfCartItem = _db.CartHeaders.Count(c => c.CartHeaderId == cartHeaderFrmDB!.CartHeaderId);
                _db.CartDetails.Remove(cartHeaderFrmDB!);
                if(totalCountOfCartItem==1)
                {
                    var cartHeaderRemove= await _db.CartHeaders.FirstOrDefaultAsync(c => c.CartHeaderId == cartHeaderFrmDB!.CartHeaderId);
                    _db.CartHeaders.Remove(cartHeaderRemove!);
                }
                await _db.SaveChangesAsync();
                _response.Result = true;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }
    }
}