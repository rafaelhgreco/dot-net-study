using WebApplication1.src.modules.product.interfaces;

namespace WebApplication1.src.modules.product.services;

public abstract class ShippingCalculatorBase : IShippingCalculator
{
    public abstract string Name { get; }

    public virtual bool IsExpress => false;

    public decimal Calculate(decimal weightKg)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(weightKg);
        return CalculateCore(weightKg);
    }

    protected abstract decimal CalculateCore(decimal weightKg);
}
