using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Gulafshan.Application.Features.Refunds.Commands.RejectRefund;

/// <summary>
/// Refund rad etish (sabab majburiy). Earning tegilmaydi — Held bo'lib qoladi va hold
/// tugagach odatdagidek Available bo'ladi.
/// </summary>
internal sealed class RejectRefundCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    INotificationService notifications,
    ILogger<RejectRefundCommandHandler> logger)
    : IRequestHandler<RejectRefundCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(
        RejectRefundCommand request,
        CancellationToken cancellationToken)
    {
        var refund = await db.RefundRequests
            .FirstOrDefaultAsync(r => r.Id == request.RefundRequestId, cancellationToken);

        if (refund is null)
            return DomainErrors.Refund.NotFound;

        if (!workContext.IsAdmin && refund.SellerId != workContext.SellerId)
            return DomainErrors.Refund.Forbidden;

        var reject = refund.Reject(workContext.UserId, request.Note);
        if (reject.IsError)
            return reject.Errors;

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
                NotificationType.RefundRejected,
                title: "Qaytarish rad etildi",
                message: "Refund so'rovingiz rad etildi",
                actionUrl: "/account?tab=orders",
                relatedEntityId: refundId,
                ct: cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Refund rad bildirishnomasida xato ({RefundId})", refundId);
        }
    }
}
