namespace WebApplication1.src.Dtos;

// DTO padronizado para mensagens de erro HTTP 400 e 404
public sealed record ApiErrorResponse(string Message);
