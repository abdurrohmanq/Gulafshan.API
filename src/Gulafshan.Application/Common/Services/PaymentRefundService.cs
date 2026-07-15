using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Common.Services;

internal sealed class PaymentRefundService(
    IApplicationDbContext db,
    IPaymentProvider paymentProvider)
    : IPaymentRefundService
{
    public async Task<ErrorOr<Success>> RefundAsync(Guid orderId, decimal amount, CancellationToken cancellationToken)
    {
        var original = await db.Payments
            .Where(p => p.OrderId == orderId
                     && p.Type == PaymentType.Payment
                     && p.Status == PaymentStatus.Paid)
            .OrderByDescending(p => p.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (original is null)
            return DomainErrors.Payment.NotFound;

        // To'lov shlyuzi orqali pulni qaytaramiz (Payme reverse; dev'da simulyatsiya).
        var providerResult = await paymentProvider.RefundAsync(original, amount, cancellationToken);
        if (providerResult.IsError)
            return providerResult.Errors;

        db.Payments.Add(Payment.CreateRefund(
            orderId, original.Method, amount, original.ExternalTransactionId ?? string.Empty));

        return Result.Success;
    }
}
