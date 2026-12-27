using WebApplication1.src.modules.product.interfaces;
using WebApplication1.src.shared;

namespace WebApplication1.src.modules.product.entities;

// 'sealed' impede que outras classes herdem de Product
public sealed class Product : EntityBase, IDiscountable
{
    private string _name = string.Empty;
    private decimal _price;

    public override string EntityType => "Product";

    // 'required' obriga quem cria o objeto a preencher estas propriedades
    public string Name
    {
        get => _name;
        private set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _name = value.Trim();
        }
    }
    public decimal Price
    {
        get => _price;
        private set
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            _price = value;
        }
    }

    internal string InternalCode => $"PRD-{Id:D4}";

    // Construtor tradicional: repassa 'id' para EntityBase e garante estado inicial valido
    public Product(int id, string name, decimal price)
        : base(id)
    {
        Name = name;
        Price = price;
    }

    public void Rename(string newName)
    {
        Name = newName;
        MarkAsUpdated();
    }

    public void ApplyDiscount(decimal percentage)
    {
        if (percentage <= 0 || percentage >= 100)
        {
            throw new ArgumentOutOfRangeException(nameof(percentage), "Discount must be between 0 and 100.");
        }
        Price = Math.Round(Price * (1 - percentage / 100m), 2);
        MarkAsUpdated();
    }

    // Sobrescreve o comportamento padrao herdado de EntityBase (polimorfismo)
    public override string GetSummary() => $"{InternalCode} - {Name} ({Price:F2})";
}
