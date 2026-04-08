using Mango.Web.Models;

namespace Mango.Web.Service
{
    public interface IOrderService
    {
        Task<ResponseDto> CreateOrderAsync(CartDto cartDto);
    }
}
