using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using User_Api_Testing.Services;

namespace User_Api_Testing.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAllProducts()
        {
            var res = _service.GetProducts();
            return Ok(res);
        }

       

    }
}
