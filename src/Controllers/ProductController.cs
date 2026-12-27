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
        // Endpoint base: GET /Product
        [HttpGet]
        public ActionResult<Product> Get()
        {
            var keyboard = new Product(1, "Mechanical Keyboard", 350.00m);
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
            var keyboard = new Product(1, "Mechanical Keyboard", 350.00m);
            return Ok(keyboard);
        }

        [HttpGet("{id:int}/discount")]
        public ActionResult<Product> ApplyDiscountPreview([FromRoute] int id, [FromQuery] decimal percentage = 10m)
        {
            if (id != 1)
            {
                return NotFound(new { Message = $"Product {id} not found." });
            }
            var keyboard = new Product(1, "Mechanical Keyboard", 350.00m);
            try
            {
                // Chama o metodo de dominio; ele atualiza Price e aciona MarkAsUpdated()
                keyboard.ApplyDiscount(percentage);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                // Traduz a violacao de regra do dominio para HTTP 400 Bad Request
                return BadRequest(new { Message = ex.Message });
            }
            return Ok(
                new
                {
                    // Como estamos dentro de WebApplication1, conseguimos ler a propriedade 'internal'
                    Code = keyboard.InternalCode,
                    Summary = keyboard.GetSummary(),
                    Product = keyboard,
                }
            );
        }
    }
}
