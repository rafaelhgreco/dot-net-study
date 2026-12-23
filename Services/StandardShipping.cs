using WebApplication1.Interfaces;

namespace WebApplication1.Services;

public class StandardShipping : IShippingCalculator
{
    public string Name => "Standard Shipping";

    public decimal Calculate(decimal weightKg) => weightKg * 5.00m;
}
