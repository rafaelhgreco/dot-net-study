using WebApplication1.src.Interfaces;

namespace WebApplication1.src.Services;

public sealed class ShippingQuoteService(
    IEnumerable<IShippingCalculator> calculators,
    decimal freeShippingThreshold = 300.00m
)
{
    public IEnumerable<object> CalculateQuotes(decimal weightKg, decimal orderSubtotal, bool expressOnly = false)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(weightKg);
        ArgumentOutOfRangeException.ThrowIfNegative(orderSubtotal);
        var selectedCalculators = expressOnly ? calculators.Where(calculator => calculator.IsExpress) : calculators;
        Console.WriteLine(selectedCalculators);

        return selectedCalculators.Select(calculator =>
        {
            var shippingOriginalCost = calculator.Calculate(weightKg);
            var isFreeShipping = !calculator.IsExpress && orderSubtotal >= freeShippingThreshold;
            var shippingFinalCost = isFreeShipping ? 0m : shippingOriginalCost;

            return new
            {
                Method = calculator.Name,
                WeightKg = weightKg,
                OrderSubtotal = orderSubtotal,
                ShippingOriginalCost = shippingOriginalCost,
                ShippingFinalCost = shippingFinalCost,
                IsFreeShipping = isFreeShipping,
            };
        });
    }
}
