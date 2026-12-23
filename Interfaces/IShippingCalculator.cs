namespace WebApplication1.Interfaces
{
    public interface IShippingCalculator
    {
        string Name { get; }

        // Calcula o custo do frete com base no peso em quilogramas
        decimal Calculate(decimal weightKg);
    }
}
