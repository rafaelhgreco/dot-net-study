using System.Text.Json.Serialization;

namespace WebApplication1.src.modules.payment.enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PaymentTypeEnum
{
    Pix,
    CreditCard,
    Boleto,
}
