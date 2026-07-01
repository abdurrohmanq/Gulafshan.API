using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Gulafshan.Application.Features.Refunds.Commands.ApproveRefund;

/// <summary>
/// Refund tasdiqlash: refund → Approved/Refunded, earning → Reversed (faqat Held),
/// pul original usul (Payme→Payme) orqali qaytadi (refund Payment yaratiladi). Bitta tranzaksiya.
/// </summary>
internal sealed class ApproveRefundCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    INotificationService notifications,
    ILogger<ApproveRefundCommandHandler> logger)
    : IRequestHandler<ApproveRefundCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(
        ApproveRefundCommand request,
        CancellationToken cancellationToken)
    {
        var refund = await db.RefundRequests
            .FirstOrDefaultAsync(r => r.Id == request.RefundRequestId, cancellationToken);

        if (refund is null)
            return DomainErrors.Refund.NotFound;

        if (!workContext.IsAdmin && refund.SellerId != workContext.SellerId)
            return DomainErrors.Refund.Forbidden;

        var approve = refund.Approve(workContext.UserId, request.Note);
        if (approve.IsError)
            return approve.Errors;

        // Earning reverse — faqat Held oynasida ishlaydi (aks holda oyna yopilgan).
        var earning = await db.SellerEarnings
            .FirstOrDefaultAsync(e => e.OrderItemId == refund.OrderItemId, cancellationToken);

        if (earning is null)
            return DomainErrors.Earning.NotHeld;

        var reverse = earning.Reverse();
        if (reverse.IsError)
            return reverse.Errors;

        // Pulni original to'lov usuli orqali qaytaramiz.
        var refundPayment = await BuildRefundPaymentAsync(refund, cancellationToken);
        if (refundPayment.IsError)
            return refundPayment.Errors;

        db.Payments.Add(refundPayment.Value);
        refund.MarkRefunded();

        await db.SaveChangesAsync(cancellationToken);

        await NotifyCustomerAsync(refund.CustomerId, refund.Id, cancellationToken);

        return Result.Success;
    }

    private async Task<ErrorOr<Payment>> BuildRefundPaymentAsync(
        RefundRequest refund, CancellationToken cancellationToken)
    {
        var orderId = await db.OrderItems
            .Where(i => i.Id == refund.OrderItemId)
            .Select(i => i.OrderId)
            .FirstOrDefaultAsync(cancellationToken);

        var original = await db.Payments
            .Where(p => p.OrderId == orderId
                     && p.Type == PaymentType.Payment
                     && p.Status == PaymentStatus.Paid)
            .OrderByDescending(p => p.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (original is null)
            return DomainErrors.Payment.NotFound;

        return Payment.CreateRefund(
            orderId, original.Method, refund.RequestedAmount, original.ExternalTransactionId ?? string.Empty);
    }

    private async Task NotifyCustomerAsync(Guid customerId, Guid refundId, CancellationToken cancellationToken)
    {
        try
        {
            var userId = await db.Customers
                .Where(c => c.Id == customerId)
                .Select(c => c.UserId)
                .FirstOrDefaultAsync(cancellationToken);

            if (userId == Guid.Empty)
                return;

            await notifications.CreateAsync(
                userId,
                NotificationType.RefundApproved,
                title: "Qaytarish tasdiqlandi",
                message: "Pul original to'lov usuli orqali qaytariladi",
                actionUrl: "/account?tab=orders",
                relatedEntityId: refundId,
                ct: cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Refund tasdiqi bildirishnomasida xato ({RefundId})", refundId);
        }
    }
}
