using MassTransit;
using Microsoft.EntityFrameworkCore;
using ProductApi.Data;
using Shared.DTOs;
using Shared.Models;

namespace ProductApi.Reposibility
{
    public class ProductRepo(ProductDBContext context, IPublishEndpoint publish) : IProduct
    {
        public async Task<ServiceResponse> AddProductAsync(Product product)
        {
            context.Products.Add(product);
            await context.SaveChangesAsync();
            await publish.Publish(product);
            return new ServiceResponse
            {
                Flag = true,
                Message = "Product added successfully."
            };
        }

        public async Task<List<Product>> GetAllProducts()
        {
            var products = await context.Products.ToListAsync();
            return products;
        }
    }
}
