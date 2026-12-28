using WebApplication1.src.modules.payment.enums;

namespace WebApplication1.src.modules.payment.service;

public sealed class CreditCardPayment(decimal feePercentage = 3.5m) : PaymentMethodBase
{
    private readonly decimal _feePercentage =
        feePercentage >= 0 && feePercentage < 100
            ? feePercentage
            : throw new ArgumentOutOfRangeException(nameof(feePercentage), "Fee percentage must be between 0 and 100.");

    public override PaymentTypeEnum Name => PaymentTypeEnum.CreditCard;

    protected override decimal CalculateTotalCore(decimal amount) =>
        Math.Round(amount * (1 + (_feePercentage / 100m)), 2);
}
