using Microsoft.AspNetCore.Mvc;
using WebApplication1.src.modules.product.dtos;
using WebApplication1.src.modules.product.entities;
using WebApplication1.src.modules.product.interfaces;
using WebApplication1.src.modules.product.services;
using WebApplication1.src.shared;

namespace WebApplication1.src.modules.product.controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    // Endpoint base: GET /Product
    [HttpGet]
    public ActionResult<ProductResponse> Get()
    {
        var keyboard = new Product(1, "Mechanical Keyboard", 350.00m);
        return Ok(ProductResponse.FromEntity(keyboard));
    }

    // Endpoint: GET /Product/1
    [HttpGet("{id:int}")]
    public ActionResult<ProductResponse> GetById([FromRoute] int id)
    {
        if (id != 1)
        {
            return NotFound(new { Message = $"Product {id} not found" });
        }
        var keyboard = new Product(1, "Mechanical Keyboard", 350.00m);
        return Ok(ProductResponse.FromEntity(keyboard));
    }

    [HttpGet("{id:int}/discount")]
    public ActionResult<DiscountPreviewResponse> ApplyDiscountPreview(
        [FromRoute] int id,
        [FromQuery] decimal percentage = 10m
    )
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
            return BadRequest(new ApiErrorResponse(ex.Message));
        }

        var response = new DiscountPreviewResponse(
            Type: keyboard.EntityType,
            Code: keyboard.InternalCode,
            Summary: keyboard.GetSummary(),
            Product: ProductResponse.FromEntity(keyboard)
        );
        return Ok(response);
    }

    // Responde em GET /Product/shipping?weightKg=2.5&expressOnly=false
    [HttpGet("shipping")]
    public ActionResult<IEnumerable<ShippingQuoteResponse>> GetShippingQuotes(
        [FromQuery] decimal weightKg = 2.5m,
        [FromQuery] decimal orderSubtotal = 350.00m,
        [FromQuery] bool expressOnly = false
    )
    {
        // Polimorfismo em acao: a mesma chamada produz resultados diferentes
        List<IShippingCalculator> calculators = [new StandardShipping(), new ExpressShipping()];

        var quoteService = new ShippingQuoteService(calculators);

        try
        {
            var quotes = quoteService.CalculateQuotes(weightKg, orderSubtotal, expressOnly);
            return Ok(quotes);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new ApiErrorResponse(ex.Message));
        }
    }
}
