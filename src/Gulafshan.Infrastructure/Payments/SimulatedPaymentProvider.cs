using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Errors;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Gulafshan.Infrastructure.Payments;

/// <summary>
/// Vaqtinchalik to'lov provayderi — Payme/Click shartnomasi ulanmaguncha. Development'da refund'ni
/// muvaffaqiyatli deb simulyatsiya qiladi (real pul harakat qilmaydi), lekin production'da xato
/// qaytaradi — shunda haqiqiy provayder ulanmaguncha prod'da refund yakunlanmaydi (soxta refund yo'q).
/// Payme ulanganda shu interfeysни PaymeRefundProvider bilan almashtiriladi.
/// </summary>
internal sealed class SimulatedPaymentProvider(
    IHostEnvironment environment,
    ILogger<SimulatedPaymentProvider> logger)
    : IPaymentProvider
{
    public Task<ErrorOr<Success>> RefundAsync(Payment originalPayment, decimal amount, CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment())
        {
            logger.LogError(
                "Refund so'raldi, lekin haqiqiy to'lov provayderi ulanmagan (Payment {PaymentId}) — production'da bloklanadi",
                originalPayment.Id);
            return Task.FromResult<ErrorOr<Success>>(DomainErrors.Payment.ProviderNotConfigured);
        }

        logger.LogWarning(
            "SIMULYATSIYA: refund {Amount} ({Method}, txn {Txn}) — real pul harakat qilmadi (dev)",
            amount, originalPayment.Method, originalPayment.ExternalTransactionId);
        return Task.FromResult<ErrorOr<Success>>(Result.Success);
    }
}
