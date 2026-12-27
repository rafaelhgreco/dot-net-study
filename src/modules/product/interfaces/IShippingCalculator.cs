namespace WebApplication1.src.modules.product.interfaces;

public interface IShippingCalculator
{
    string Name { get; }

    bool IsExpress { get; }

    // Calcula o custo do frete com base no peso em quilogramas
    decimal Calculate(decimal weightKg);
}
