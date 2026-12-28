using WebApplication1.src.modules.payment.enums;

namespace WebApplication1.src.modules.payment.service;

public sealed class PixPayment : PaymentMethodBase
{
    public override PaymentTypeEnum Name => PaymentTypeEnum.Pix;
    public override bool IsInstant => true;

    protected override decimal CalculateTotalCore(decimal amount) => amount;
}
