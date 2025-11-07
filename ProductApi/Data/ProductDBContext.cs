using Microsoft.EntityFrameworkCore;
using Shared.Models;

namespace ProductApi.Data
{
    public class ProductDBContext : DbContext
    {
        public ProductDBContext(DbContextOptions<ProductDBContext> options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
    }
}
