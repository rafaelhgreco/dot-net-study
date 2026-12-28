using WebApplication1.src.modules.product.entities;

namespace WebApplication1.src.modules.product.dtos;

public sealed record ProductResponse(int Id, string Name, decimal Price, DateTime CreatedAt, DateTime? UpdatedAt)
{
    public static ProductResponse FromEntity(Product product) =>
        new(product.Id, product.Name, product.Price, product.CreatedAt, product.UpdatedAt);
}
