using WebApplication1.src.modules.payment.dtos.request;
using WebApplication1.src.modules.payment.dtos.response;
using WebApplication1.src.modules.payment.entities;
using WebApplication1.src.modules.payment.enums;
using WebApplication1.src.modules.payment.interfaces;

namespace WebApplication1.src.modules.payment.service;

public sealed class PaymentService(
    IEnumerable<IPaymentMethod> paymentMethods,
    decimal instantDiscountThreshold = 200.00m,
    decimal instantDiscountPercentage = 5.0m
)
{
    public IEnumerable<PaymentTypeEnum> GetAvailableMethods() => paymentMethods.Select(method => method.Name);

    public PaymentReceiptResponse ProcessPayment(ProcessPaymentRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.PaymentMethod);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.Amount);

        if (
            !Enum.TryParse<PaymentTypeEnum>(request.PaymentMethod?.Trim(), ignoreCase: true, out var paymentType)
            || !Enum.IsDefined(typeof(PaymentTypeEnum), paymentType)
        )
        {
            var validMethods = string.Join(", ", GetAvailableMethods());
            throw new ArgumentException(
                $"Unsupported payment method '{request.PaymentMethod}'. Valid options: {validMethods}.",
                nameof(request.PaymentMethod)
            );
        }

        var selectedMethod = paymentMethods.FirstOrDefault(method => method.Name == paymentType)
            ?? throw new InvalidOperationException($"Método de pagamento '{paymentType}' não encontrado.");

        // Polimorfismo: chama CalculateTotal sem saber qual classe concreta esta por tras
        var originalAmount = request.Amount;
        var totalWithFee = selectedMethod.CalculateTotal(originalAmount);
        var feeAmount = Math.Round(totalWithFee - originalAmount, 2);

        // Regra de composicao: 5% de desconto se for instantaneo e >= 200.00
        var hasInstantDiscount = selectedMethod.IsInstant && originalAmount >= instantDiscountThreshold;
        var discountAmount = hasInstantDiscount
            ? Math.Round(originalAmount * (instantDiscountPercentage / 100m), 2)
            : 0m;

        var finalAmount = Math.Round(totalWithFee - discountAmount, 2);

        var payment = new PaymentEntity(1, finalAmount, request.Description);
        payment.MarkAsPaid();

        return new PaymentReceiptResponse(
            Payment: PaymentResponse.FromEntity(payment),
            Method: selectedMethod.Name,
            OriginalAmount: originalAmount,
            FeeAmount: feeAmount,
            DiscountAmount: discountAmount,
            FinalAmount: finalAmount,
            HasInstantDiscount: hasInstantDiscount
        );
    }

    public PaymentResponse RefundPreview(int id, decimal amount)
    {
        var payment = new PaymentEntity(id, amount, "Simulated refund");
        payment.MarkAsPaid();

        // Uso desacoplado atraves da interface IRefundable
        IRefundable refundable = payment;
        refundable.Refund();

        return PaymentResponse.FromEntity(payment);
    }
}
