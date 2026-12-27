namespace WebApplication1.src.modules.product.services;

public sealed class StandardShipping(decimal ratePerKg = 5.00m) : ShippingCalculatorBase
{
    public override string Name => "Standard Shipping";

    protected override decimal CalculateCore(decimal weightKg) => weightKg * ratePerKg;
}
