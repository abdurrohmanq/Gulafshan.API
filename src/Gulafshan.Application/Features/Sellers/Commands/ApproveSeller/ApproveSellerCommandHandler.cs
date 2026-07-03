using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Gulafshan.Application.Features.Sellers.Commands.ApproveSeller;

/// <summary>Admin sotuvchini tasdiqlaydi: seller Active + do'kon faollashtiriladi.</summary>
internal sealed class ApproveSellerCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    INotificationService notifications,
    ILogger<ApproveSellerCommandHandler> logger)
    : IRequestHandler<ApproveSellerCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        ApproveSellerCommand request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        var seller = await db.Sellers
            .FirstOrDefaultAsync(s => s.Id == request.SellerId, cancellationToken);

        if (seller is null)
            return DomainErrors.Seller.NotFound;

        var store = await db.Stores
            .FirstOrDefaultAsync(s => s.Id == seller.StoreId, cancellationToken);

        if (store is null)
            return DomainErrors.Store.NotFound;

        seller.Approve();
        store.Activate();

        await db.SaveChangesAsync(cancellationToken);

        await NotifySellerAsync(seller.UserId, store.Name, seller.Id, cancellationToken);

        return Result.Updated;
    }

    private async Task NotifySellerAsync(Guid sellerUserId, string storeName, Guid sellerId, CancellationToken cancellationToken)
    {
        if (sellerUserId == Guid.Empty)
            return;

        try
        {
            await notifications.CreateAsync(
                sellerUserId,
                NotificationType.ApplicationApproved,
                title: "Arizangiz tasdiqlandi",
                message: $"{storeName} do'koningiz faollashtirildi",
                actionUrl: "/seller",
                relatedEntityId: sellerId,
                data: new Dictionary<string, string> { ["storeName"] = storeName },
                ct: cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Sotuvchi tasdiq bildirishnomasida xato (seller {SellerId})", sellerId);
        }
    }
}
