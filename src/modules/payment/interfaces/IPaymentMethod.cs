using WebApplication1.src.modules.payment.enums;

namespace WebApplication1.src.modules.payment.interfaces;

public interface IPaymentMethod
{
    PaymentTypeEnum Name { get; }
    bool IsInstant { get; }
    decimal CalculateTotal(decimal amount);
}
