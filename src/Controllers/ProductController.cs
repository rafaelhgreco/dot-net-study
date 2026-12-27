using Microsoft.AspNetCore.Mvc;
using WebApplication1.src.Interfaces;
using WebApplication1.src.Models;
using WebApplication1.src.Services;

namespace WebApplication1.src.Controllers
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

        // Responde em GET /Product/shipping?weightKg=2.5&expressOnly=false
        [HttpGet("shipping")]
        public ActionResult<IEnumerable<object>> GetShippingQuotes(
            [FromQuery] decimal weightKg = 2.5m,
            [FromQuery] bool expressOnly = false
        )
        {
            if (weightKg <= 0)
            {
                return BadRequest(new { Message = "Weight must be greater than zero." });
            }
            // Polimorfismo em acao: a mesma chamada produz resultados diferentes
            List<IShippingCalculator> calculators = [new StandardShipping(), new ExpressShipping()];

            if (expressOnly)
            {
                calculators = [new ExpressShipping()];
            }

            var quotes = calculators.Select(calculator => new
            {
                Method = calculator.Name,
                WeightKg = weightKg,
                Cost = calculator.Calculate(weightKg),
            });
            return Ok(quotes);
        }

        [HttpGet("{id:int}")]
        public ActionResult<Product> GetById([FromRoute] int id)
        {
            if (id != 1)
            {
                return NotFound(new { Message = $"Product {id} not found" });
            }
            var keyboard = new Product
            {
                Id = 1,
                Name = "Mechanical Keyboard",
                Price = 350.00m,
            };
            return Ok(keyboard);
        }
    }
}
