using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Gulafshan.Application.Features.Refunds.Commands.ApproveRefund;

/// <summary>
/// Refundni tasdiqlash (return-first): so'rov → Approved. Pul HALI qaytmaydi — mijoz mahsulotni
/// qaytarib yuboradi, seller qabul qilgach (ConfirmRefundReceived) pul reverse qilinadi.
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
                title: "Qaytarish tasdiqlandi",
                message: "Mahsulotni qaytarib yuboring — sotuvchi qabul qilgach pul qaytariladi",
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
