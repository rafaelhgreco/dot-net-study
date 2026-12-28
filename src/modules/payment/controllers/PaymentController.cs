using Microsoft.AspNetCore.Mvc;
using WebApplication1.src.modules.payment.dtos.request;
using WebApplication1.src.modules.payment.dtos.response;
using WebApplication1.src.modules.payment.interfaces;
using WebApplication1.src.modules.payment.service;
using WebApplication1.src.shared;

namespace WebApplication1.src.modules.payment.controllers;

[ApiController]
[Route("[controller]")]
public sealed class PaymentController : ControllerBase
{
    // Helper privado para montar o servico (sera substituido por Injecao de Dependencia)
    private static PaymentService CreatePaymentService()
    {
        List<IPaymentMethod> methods = [new PixPayment(), new CreditCardPayment()];

        return new PaymentService(methods);
    }

    // Lista as formas de pagamento disponiveis: GET /Payment/methods
    [HttpGet("methods")]
    public ActionResult<IEnumerable<string>> GetMethods()
    {
        var service = CreatePaymentService();
        return Ok(service.GetAvailableMethods());
    }

    // Processa um pagamento via corpo JSON: POST /Payment
    [HttpPost]
    public ActionResult<PaymentReceiptResponse> Process([FromBody] ProcessPaymentRequest request)
    {
        var service = CreatePaymentService();

        try
        {
            var receipt = service.ProcessPayment(request);
            return Ok(receipt);
        }
        catch (ArgumentException ex)
        {
            // ArgumentException captura tambem ArgumentOutOfRangeException -> HTTP 400
            return BadRequest(new ApiErrorResponse(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            // Transicao de estado invalida na entidade -> HTTP 409 Conflict
            return Conflict(new ApiErrorResponse(ex.Message));
        }
    }

    // Simula um estorno para testar Pending -> Paid -> Refunded:
    // GET /Payment/1/refund-preview?amount=300
    [HttpGet("{id:int}/refund-preview")]
    public ActionResult<PaymentResponse> RefundPreview([FromRoute] int id, [FromQuery] decimal amount = 300.00m)
    {
        if (id != 1)
        {
            return NotFound(new ApiErrorResponse($"Payment {id} not found."));
        }

        var service = CreatePaymentService();

        try
        {
            var refundedPayment = service.RefundPreview(id, amount);
            return Ok(refundedPayment);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiErrorResponse(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new ApiErrorResponse(ex.Message));
        }
    }
}
