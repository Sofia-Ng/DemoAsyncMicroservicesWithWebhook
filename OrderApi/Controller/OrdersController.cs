using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderApi.Repository;
using Shared.Models;

namespace OrderApi.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController(IOrder order) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> AddOrderAsync(Order orderModel)
        {
            var response = await order.AddOrderAsync(orderModel);
            if (response.Flag)
            {
                return Ok(response.Message);
            }
            return BadRequest(response.Message);
        }
    }
}
