public abstract class EntityBase
{
    public int Id { get; set; }
    public DateTime DataCriacao { get; private set; } = DateTime.UtcNow;
}
