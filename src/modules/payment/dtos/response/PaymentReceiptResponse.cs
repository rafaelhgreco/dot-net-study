using WebApplication1.src.modules.payment.enums;

namespace WebApplication1.src.modules.payment.dtos.response;

public sealed record PaymentReceiptResponse(
    PaymentResponse Payment,
    PaymentTypeEnum Method,
    decimal OriginalAmount,
    decimal FeeAmount,
    decimal DiscountAmount,
    decimal FinalAmount,
    bool HasInstantDiscount
);
