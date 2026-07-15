using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Gulafshan.Application.Features.Refunds.Commands.ConfirmRefundReceived;

/// <summary>
/// Tovar qabul qilindi → pul reverse. Tartib: earning Held→Reversed, pul original usul orqali qaytadi
/// (IPaymentRefundService — Payme reverse; dev'da simulyatsiya), refund → Refunded. Bitta tranzaksiya.
/// </summary>
internal sealed class ConfirmRefundReceivedCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    IPaymentRefundService refundService,
    INotificationService notifications,
    ILogger<ConfirmRefundReceivedCommandHandler> logger)
    : IRequestHandler<ConfirmRefundReceivedCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(
        ConfirmRefundReceivedCommand request,
        CancellationToken cancellationToken)
    {
        var refund = await db.RefundRequests
            .FirstOrDefaultAsync(r => r.Id == request.RefundRequestId, cancellationToken);

        if (refund is null)
            return DomainErrors.Refund.NotFound;

        if (!workContext.IsAdmin && refund.SellerId != workContext.SellerId)
            return DomainErrors.Refund.Forbidden;

        if (refund.Status != RefundStatus.Approved)
            return DomainErrors.Refund.NotApproved;

        // Earning reverse — faqat Held oynasida (payout bo'lib ketgan bo'lsa admin qo'lda hal qiladi).
        var earning = await db.SellerEarnings
            .FirstOrDefaultAsync(e => e.OrderItemId == refund.OrderItemId, cancellationToken);
        if (earning is null)
            return DomainErrors.Earning.NotHeld;

        var reverse = earning.Reverse();
        if (reverse.IsError)
            return reverse.Errors;

        var orderId = await db.OrderItems
            .Where(i => i.Id == refund.OrderItemId)
            .Select(i => i.OrderId)
            .FirstOrDefaultAsync(cancellationToken);

        // Pulni original to'lov usuli orqali qaytaramiz (umumiy servis — cancel bilan bir xil yo'l).
        var money = await refundService.RefundAsync(orderId, refund.RequestedAmount, cancellationToken);
        if (money.IsError)
            return money.Errors;

        refund.MarkRefunded();
        await db.SaveChangesAsync(cancellationToken);

        await NotifyCustomerAsync(refund.CustomerId, refund.Id, cancellationToken);

        return Result.Success;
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
                title: "Pul qaytarildi",
                message: "Qaytarilgan mahsulot qabul qilindi — pul original to'lov usuli orqali qaytarildi",
                actionUrl: "/account?tab=orders",
                relatedEntityId: refundId,
                ct: cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Refund yakuni bildirishnomasida xato ({RefundId})", refundId);
        }
    }
}
