using WebApplication1.src.Interfaces;

namespace WebApplication1.src.Services;

public class StandardShipping : IShippingCalculator
{
    public string Name => "Standard Shipping";

    public decimal Calculate(decimal weightKg) => weightKg * 5.00m;
}
