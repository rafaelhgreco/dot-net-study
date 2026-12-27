namespace WebApplication1.src.Models;

public abstract class EntityBase(int id)
{
    // Validacao na criacao; 'init' impede alteracao posterior
    public int Id { get; init; } = id > 0 ? id : throw new ArgumentOutOfRangeException(nameof(id));

    // Data de auditoria protegida; 'private set' impede alteracao externa
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; private set; }

    public abstract string EntityType { get; }

    protected void MarkAsUpdated()
    {
        UpdatedAt = DateTime.UtcNow;
    }

    // Metodo virtual: oferece um comportamento padrao que classes filhas podem sobrescrever
    public virtual string GetSummary() => $"{EntityType} #{Id}";
}
