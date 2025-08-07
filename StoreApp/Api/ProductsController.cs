using Microsoft.AspNetCore.Mvc;
using StoreApp.Services.Contracts;

namespace StoreApp.Api
{
    [Route("api/products")]
    [ApiController]
 
    public class ProductsController : ControllerBase
    {
        private IServiceManager _manager;

        public ProductsController(IServiceManager manager)
        {
            _manager = manager;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            return Ok(_manager.ProductService.GetAllProducts(false));
        }

    }
}
