namespace WebApplication1.src.Models
{
    // 'sealed' impede que outras classes herdem de Product
    public sealed class Product : EntityBase
    {
        // 'required' obriga quem cria o objeto a preencher estas propriedades
        public required string Name { get; set; }
        public required decimal Price { get; set; }

        // Sobrescreve o comportamento padrao herdado de EntityBase (polimorfismo)
        public override string GetSumarry() => $"{Name} ({Price:F2})";
    }
}
