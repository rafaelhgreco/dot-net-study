using WebApplication1.src.Interfaces;

namespace WebApplication1.src.Services
{
    public class ExpressShipping : IShippingCalculator
    {
        public string Name => "Express Shipping";

        public decimal Calculate(decimal weightKg) => (weightKg * 12.00m) + 15.00m;
    }
}
