using WebApplication1.src.modules.product.dtos;
using WebApplication1.src.modules.product.interfaces;

namespace WebApplication1.src.modules.product.services;

public sealed class ShippingQuoteService(
    IEnumerable<IShippingCalculator> calculators,
    decimal freeShippingThreshold = 300.00m
)
{
    public IEnumerable<ShippingQuoteResponse> CalculateQuotes(
        decimal weightKg,
        decimal orderSubtotal,
        bool expressOnly = false
    )
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(weightKg);
        ArgumentOutOfRangeException.ThrowIfNegative(orderSubtotal);
        var selectedCalculators = expressOnly ? calculators.Where(calculator => calculator.IsExpress) : calculators;

        return selectedCalculators.Select(calculator =>
        {
            var shippingOriginalCost = calculator.Calculate(weightKg);
            var isFreeShipping = !calculator.IsExpress && orderSubtotal >= freeShippingThreshold;
            var shippingFinalCost = isFreeShipping ? 0m : shippingOriginalCost;

            return new ShippingQuoteResponse(
                Method: calculator.Name,
                WeightKg: weightKg,
                OrderSubtotal: orderSubtotal,
                ShippingOriginalCost: shippingOriginalCost,
                ShippingFinalCost: shippingFinalCost,
                IsFreeShipping: isFreeShipping
            );
        });
    }
}
