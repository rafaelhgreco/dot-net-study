using WebApplication1.src.Models;

namespace WebApplication1.src.Dtos;

public sealed record ProductResponse(int Id, string Name, decimal Price, DateTime CreatedAt, DateTime? UpdateAt)
{
    public static ProductResponse FromEntity(Product product) =>
        new(product.Id, product.Name, product.Price, product.CreatedAt, product.UpdatedAt);
}
