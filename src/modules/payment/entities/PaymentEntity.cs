using WebApplication1.src.modules.payment.enums;
using WebApplication1.src.modules.payment.interfaces;
using WebApplication1.src.shared;

namespace WebApplication1.src.modules.payment.entities;

public sealed class PaymentEntity : EntityBase, IRefundable
{
    private decimal _amount;
    public override string EntityType => "Payment";

    public decimal Amount
    {
        get => _amount;
        private set
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            _amount = value;
        }
    }

    public PaymentStatusEnum Status { get; private set; } = PaymentStatusEnum.Pending;

    public string? Description { get; private set; }

    public PaymentEntity(int id, decimal amount, string? description = null)
        : base(id)
    {
        Amount = amount;
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }

    public void MarkAsPaid()
    {
        if (Status != PaymentStatusEnum.Pending)
        {
            throw new InvalidOperationException($"Cannot mark a payment as paid when status is {Status}.");
        }

        Status = PaymentStatusEnum.Paid;
        MarkAsUpdated();
    }

    public void Refund()
    {
        if (Status != PaymentStatusEnum.Paid)
        {
            throw new InvalidOperationException($"Cannot refund a payment when status is {Status}.");
        }

        Status = PaymentStatusEnum.Refunded;
        MarkAsUpdated();
    }

    public override string GetSummary() => $"{EntityType} #{Id} - {Amount:F2} ({Status})";
}
