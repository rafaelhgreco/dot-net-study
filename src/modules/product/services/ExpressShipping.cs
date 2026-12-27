namespace WebApplication1.src.modules.product.services;

public sealed class ExpressShipping(decimal ratePerKg = 12.00m, decimal baseFee = 15.00m) : ShippingCalculatorBase
{
    public override string Name => "Express Shipping";

    public override bool IsExpress => true;

    protected override decimal CalculateCore(decimal weightKg) => (weightKg * ratePerKg) + baseFee;
}
