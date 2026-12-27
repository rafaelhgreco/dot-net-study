namespace WebApplication1.src.modules.product.dtos;

// DTO tipado para a resposta de desconto (agora usa ProductResponse, nao a entidade)
public sealed record DiscountPreviewResponse(string Type, string Code, string Summary, ProductResponse Product);
