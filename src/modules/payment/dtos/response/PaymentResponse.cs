using WebApplication1.src.modules.payment.entities;
using WebApplication1.src.modules.payment.enums;

namespace WebApplication1.src.modules.payment.dtos.response;

public sealed record PaymentResponse(
    int Id,
    decimal Amount,
    PaymentStatusEnum Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt
)
{
    public static PaymentResponse FromEntity(PaymentEntity payment) =>
        new(payment.Id, payment.Amount, payment.Status, payment.CreatedAt, payment.UpdatedAt);
}
