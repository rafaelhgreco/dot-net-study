using WebApplication1.Interfaces;

namespace WebApplication1.Services
{
    public class ExpressShipping : IShippingCalculator
    {
        public string Name => "Express Shipping";

        public decimal Calculate(decimal weightKg) => (weightKg * 12.00m) + 15.00m;
    }
}
