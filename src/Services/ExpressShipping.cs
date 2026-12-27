using WebApplication1.src.Interfaces;

namespace WebApplication1.src.Services
{
    public class ExpressShipping(decimal ratePerKg = 12.00m, decimal baseFee = 15.00m) : IShippingCalculator
    {
        public string Name => "Express Shipping";

        public decimal Calculate(decimal weightKg)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(weightKg);
            return (weightKg * ratePerKg) + baseFee;
        }
    }
}
