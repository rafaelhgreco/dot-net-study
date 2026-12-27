namespace WebApplication1.src.Dtos;

// DTO tipado para cada cotacao de frete
public sealed record ShippingQuoteResponse(
    string Method,
    decimal WeightKg,
    decimal OrderSubtotal,
    decimal ShippingOriginalCost,
    decimal ShippingFinalCost,
    bool IsFreeShipping
);
