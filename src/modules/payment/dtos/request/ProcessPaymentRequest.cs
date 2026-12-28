using System.ComponentModel.DataAnnotations;

namespace WebApplication1.src.modules.payment.dtos.request;

// Em records posicionais, os atributos de validacao vao no PARAMETRO (sem 'property:')
public sealed record ProcessPaymentRequest(
    [Range(0.01, 999_999_999.99, ErrorMessage = "Amount must be greater than zero.")] decimal Amount,
    [Required(ErrorMessage = "Payment method is required.")] string PaymentMethod,
    string? Description = null
);
