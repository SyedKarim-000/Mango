using Mango.Web.Models;

namespace Mango.Web.Service
{
    public interface IProductService
    {
        Task<ResponseDto> GetProductAsync(string couponCode);
        Task<ResponseDto> GetAllProductAsync();
        Task<ResponseDto> GetProductByIdAsync(int id);
        Task<ResponseDto> CreateProductAsync(ProductDto productDto);
        Task<ResponseDto> UpdateProductAsync(ProductDto productDto);
        Task<ResponseDto> DeleteProduct(int id);
    }
}
