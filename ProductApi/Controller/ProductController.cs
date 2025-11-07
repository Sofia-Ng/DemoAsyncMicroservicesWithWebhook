using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductApi.Reposibility;
using Shared.DTOs;
using Shared.Models;

namespace ProductApi.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController(IProduct productInterface) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<ServiceResponse>> CreateProduct([FromBody] Product product)
        {
            var response = await productInterface.AddProductAsync(product);
            return response.Flag ? Ok(response) : BadRequest(response);
        }

        [HttpGet]
        public async Task<ActionResult<List<Product>>> GetAllProducts() => await productInterface.GetAllProducts();
    }
}
