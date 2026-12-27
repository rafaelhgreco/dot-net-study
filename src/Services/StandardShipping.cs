using WebApplication1.src.Interfaces;

namespace WebApplication1.src.Services;

public class StandardShipping(decimal ratePerKg = 5.00m) : IShippingCalculator
{
    public string Name => "Standard Shipping";

    public decimal Calculate(decimal weightKg)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(weightKg);
        return weightKg * ratePerKg;
    }
}
