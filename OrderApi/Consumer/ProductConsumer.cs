using MassTransit;
using OrderApi.Data;
using Shared.Models;

namespace OrderApi.Consumer
{
    public class ProductConsumer(OrderDBContext orderDB) : IConsumer<Product>
    {
        public async Task Consume(ConsumeContext<Product> context)
        {
            orderDB.Products.Add(context.Message);
            await orderDB.SaveChangesAsync();
        }
    }
}
