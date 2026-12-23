namespace WebApplication1.src.Models;

public abstract class EntityBase
{
    // Identificador unico; 'init' permite definir apenas na criacao do objeto
    public int Id { get; init; }

    // Data de auditoria protegida; 'private set' impede alteracao externa
    public DateTime CreatedAt { get; private set; } = DateTime.Now;

    // Metodo virtual: oferece um comportamento padrao que classes filhas podem sobrescrever
    public virtual string GetSumarry() => $"Entity #{Id}";
}
