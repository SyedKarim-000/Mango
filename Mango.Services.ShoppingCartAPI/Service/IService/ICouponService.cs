using Mango.Services.ShoppingCartAPI.Models;

namespace Mango.Services.ShoppingCartAPI.Service
{
    public interface ICouponService
    {
        Task<CouponDto> GetCoupon(string couponCode);
    }
}