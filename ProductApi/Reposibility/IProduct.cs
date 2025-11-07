using Shared.DTOs;
using Shared.Models;

namespace ProductApi.Reposibility
{
    public interface IProduct
    {
        Task<ServiceResponse> AddProductAsync(Product product);
        Task<List<Product>> GetAllProducts();
    }
}
