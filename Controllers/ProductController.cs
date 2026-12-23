using Microsoft.AspNetCore.Mvc;
using WebApplication1.Interfaces;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductController : ControllerBase
    {
        // Responde em GET /Product
        [HttpGet]
        public ActionResult<Product> Get()
        {
            var keyboard = new Product
            {
                Id = 1,
                Name = "Mechanical Keyboard",
                Price = 350.00m,
            };
            return Ok(keyboard);
        }

        // Responde em GET /Product/shipping?weightKg=2.5
        public IActionResult GetShippingQuotes([FromQuery] decimal weightKg = 2.5m)
        {
            List<IShippingCalculator> calculators = [new StandardShipping(), new ExpressShipping()];
        }
    }
}
