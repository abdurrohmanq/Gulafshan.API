using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Gulafshan.Application.Features.Sellers.Commands.RejectSeller;

/// <summary>Admin sotuvchi arizasini rad etadi: seller Rejected + do'kon faolsizlantiriladi.</summary>
internal sealed class RejectSellerCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    INotificationService notifications,
    ILogger<RejectSellerCommandHandler> logger)
    : IRequestHandler<RejectSellerCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        RejectSellerCommand request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        var seller = await db.Sellers
            .FirstOrDefaultAsync(s => s.Id == request.SellerId, cancellationToken);

        if (seller is null)
            return DomainErrors.Seller.NotFound;

        seller.Reject(request.Reason);

        var store = await db.Stores
            .FirstOrDefaultAsync(s => s.Id == seller.StoreId, cancellationToken);
        store?.Deactivate();

        await db.SaveChangesAsync(cancellationToken);

        await NotifySellerAsync(seller.UserId, request.Reason, seller.Id, cancellationToken);

        return Result.Updated;
    }

    private async Task NotifySellerAsync(Guid sellerUserId, string reason, Guid sellerId, CancellationToken cancellationToken)
    {
        if (sellerUserId == Guid.Empty)
            return;

        try
        {
            await notifications.CreateAsync(
                sellerUserId,
                NotificationType.ApplicationRejected,
                title: "Arizangiz rad etildi",
                message: $"Sababi: {reason}",
                actionUrl: "/become-seller",
                relatedEntityId: sellerId,
                data: new Dictionary<string, string> { ["reason"] = reason },
                ct: cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Sotuvchi rad bildirishnomasida xato (seller {SellerId})", sellerId);
        }
    }
}
