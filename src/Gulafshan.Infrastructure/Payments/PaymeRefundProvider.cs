using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Common.Payme;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Errors;
using Microsoft.Extensions.Logging;

namespace Gulafshan.Infrastructure.Payments;

/// <summary>
/// Haqiqiy Payme refund provayderi — chekni bekor qilib (<c>receipts.cancel</c>) pulni original
/// kartaga qaytaradi. Production'da <see cref="IPaymentProvider"/> sifatida ishlatiladi
/// (Development'da SimulatedPaymentProvider).
/// ⚠ receipts.cancel butun chekni bekor qiladi (to'liq summa) — Payme qisman refundni qo'llab-quvvatlamaydi.
/// Bir buyurtma = bir chek bo'lgani uchun ko'p elementli buyurtmada bitta element refundida butun buyurtma
/// qaytadi. Qisman refund kerak bo'lsa — kelajakda har element uchun alohida chek (out of scope).
/// </summary>
internal sealed class PaymeRefundProvider(
    IPaymeReceiptsService receipts,
    ILogger<PaymeRefundProvider> logger)
    : IPaymentProvider
{
    public async Task<ErrorOr<Success>> RefundAsync(
        Payment originalPayment, decimal amount, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(originalPayment.PaymeReceiptId))
        {
            logger.LogError(
                "Payme refund: to'lovda receipt id yo'q — chek yaratilmagan (Payment {PaymentId})",
                originalPayment.Id);
            return DomainErrors.Payment.ProviderNotConfigured;
        }

        logger.LogInformation(
            "Payme refund: receipts.cancel (receipt {ReceiptId}, so'ralgan {Amount})",
            originalPayment.PaymeReceiptId, amount);

        return await receipts.CancelReceiptAsync(originalPayment.PaymeReceiptId, cancellationToken);
    }
}
