using WebApplication1.src.modules.payment.enums;
using WebApplication1.src.modules.payment.interfaces;

namespace WebApplication1.src.modules.payment.service;

public abstract class PaymentMethodBase : IPaymentMethod
{
    public abstract PaymentTypeEnum Name { get; }
    public virtual bool IsInstant => false;

    public decimal CalculateTotal(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        return CalculateTotalCore(amount);
    }

    protected abstract decimal CalculateTotalCore(decimal amount);
}
