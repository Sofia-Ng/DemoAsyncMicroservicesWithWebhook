using MassTransit;
using Microsoft.EntityFrameworkCore;
using OrderApi.Data;
using Shared.DTOs;
using Shared.Models;
using System.Text;

namespace OrderApi.Repository
{
    public class OrderRepo(OrderDBContext orderDB, IPublishEndpoint endpoint) : IOrder
    {
        public async Task<ServiceResponse> AddOrderAsync(Order order)
        {
            orderDB.Add(order);
            await orderDB.SaveChangesAsync();
            var orderSummary = await GetOrderSummaryAsync();

            var content = BuildOrderEmailBody(
                orderSummary.Id,
                orderSummary.ProductName,
                orderSummary.ProductDecimal,
                orderSummary.Quantity,
                orderSummary.TotalAmount,
                orderSummary.Date
            );

            await endpoint.Publish(new EmailDTO("Order Information", content));
            await ClearOrderTable();
            return new ServiceResponse(true, "Order created successfully");
        }

        public async Task<List<Order>> GetAllOrdersAsync()
        {
            return await orderDB.Orders.ToListAsync();
        }

        public async Task<OrderSummary> GetOrderSummaryAsync()
        {
            var order = await orderDB.Orders.FirstOrDefaultAsync();
            if (order == null)
            {
                throw new InvalidOperationException("No orders found.");
            }

            var products = await orderDB.Products.ToListAsync();
            var productInfo = products.Find(x => x.Id == order!.ProductId);

            if (productInfo == null)
            {
                throw new InvalidOperationException("Product information not found.");
            }

            return new OrderSummary(
                Id: order.Id,
                ProductId: order.ProductId,
                ProductName: productInfo.Name ?? string.Empty,
                ProductDecimal: productInfo.Price,
                Quantity: order.Quantity,
                TotalAmount: order.Quantity * productInfo.Price,
                Date: order.Date
            );
        }

        private string BuildOrderEmailBody(int orderId,
            string productName, decimal price, int orderQuantity, decimal totalAmount, DateTime date)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<h1><strong>Order Information </strong></h1>");
            sb.AppendLine($"<p><strong>Order ID: </strong> {orderId}</p>");

            sb.AppendLine("<h2>Order Item:</h2>");
            sb.AppendLine("<ul>");
            sb.AppendLine($"<li>Name: {productName}</li>");
            sb.AppendLine($"<li>Price: {price}</li>");
            sb.AppendLine($"<li>Quantity: {orderQuantity}</li>");
            sb.AppendLine($"<li>Total Amount: {totalAmount}</li>");
            sb.AppendLine($"<li>Ordered Date: {date}</li>");
            sb.AppendLine("</ul>");

            sb.AppendLine("<p>Thank you for your order!</p>");
            return sb.ToString();
        }


        private async Task ClearOrderTable()
        {
            var orders = await orderDB.Orders.ToListAsync();
            orderDB.Orders.RemoveRange(orders);
            await orderDB.SaveChangesAsync();
        }
    }
}
