using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Gulafshan.Application.Features.Payouts.Commands.CompletePayout;

internal sealed class CompletePayoutCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    INotificationService notifications,
    ILogger<CompletePayoutCommandHandler> logger)
    : IRequestHandler<CompletePayoutCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(
        CompletePayoutCommand request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        var payout = await db.Payouts
            .FirstOrDefaultAsync(p => p.Id == request.PayoutId, cancellationToken);

        if (payout is null)
            return DomainErrors.Payout.NotFound;

        if (payout.Status != PayoutStatus.Pending)
            return DomainErrors.Payout.AlreadyProcessed;

        payout.Complete(workContext.UserId, request.ReferenceNumber);
        await db.SaveChangesAsync(cancellationToken);

        await NotifySellerAsync(payout.SellerId, payout.Id, cancellationToken);

        return Result.Success;
    }

    private async Task NotifySellerAsync(Guid sellerId, Guid payoutId, CancellationToken cancellationToken)
    {
        try
        {
            var userId = await db.Sellers
                .Where(s => s.Id == sellerId)
                .Select(s => s.UserId)
                .FirstOrDefaultAsync(cancellationToken);

            if (userId == Guid.Empty)
                return;

            await notifications.CreateAsync(
                userId,
                NotificationType.PayoutCompleted,
                title: "To'lov amalga oshirildi",
                message: "Payout bank kartangizga o'tkazildi",
                actionUrl: "/seller/balance",
                relatedEntityId: payoutId,
                ct: cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Payout bildirishnomasida xato ({PayoutId})", payoutId);
        }
    }
}
