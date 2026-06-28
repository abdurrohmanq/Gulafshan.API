using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Gulafshan.Application.Features.Sellers.Commands.CreateSeller;

internal sealed class CreateSellerCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    INotificationService notifications,
    IAdminQueryService adminQuery,
    ILogger<CreateSellerCommandHandler> logger)
    : IRequestHandler<CreateSellerCommand, ErrorOr<Guid>>
{
    public async Task<ErrorOr<Guid>> Handle(
        CreateSellerCommand request,
        CancellationToken cancellationToken)
    {
        var userId = workContext.UserId;

        var alreadyExists = await db.Sellers
            .AnyAsync(s => s.UserId == userId, cancellationToken);

        if (alreadyExists)
            return DomainErrors.Seller.AlreadyExists;

        var storeName = await db.Stores
            .Where(s => s.Id == request.StoreId)
            .Select(s => s.Name)
            .FirstOrDefaultAsync(cancellationToken);

        if (storeName is null)
            return DomainErrors.Store.NotFound;

        var seller = Seller.Create(
            userId,
            request.FirstName,
            request.LastName,
            request.MiddleName,
            request.Phone,
            request.StoreId);

        db.Sellers.Add(seller);
        await db.SaveChangesAsync(cancellationToken);

        await NotifyAdminsAsync(seller.Id, storeName, cancellationToken);

        return seller.Id;
    }

    /// <summary>
    /// Barcha adminlarga "yangi ariza" bildirishnomasi (best-effort). Bildirishnoma yon ta'sir —
    /// xato bo'lsa ariza yaratish muvaffaqiyatini buzmaydi (log qilinadi).
    /// </summary>
    private async Task NotifyAdminsAsync(Guid sellerId, string storeName, CancellationToken cancellationToken)
    {
        try
        {
            var adminIds = await adminQuery.GetAdminUserIdsAsync(cancellationToken);
            if (adminIds.Count == 0)
                return;

            await notifications.CreateManyAsync(
                adminIds,
                NotificationType.SellerApplicationSubmitted,
                // Til-neytral fallback (UI `Type`+`Data` orqali joriy tilda render qiladi).
                title: "Yangi sotuvchi arizasi",
                message: $"{storeName} do'koni ariza yubordi",
                actionUrl: "/admin/applications",
                relatedEntityId: sellerId,
                data: new Dictionary<string, string> { ["storeName"] = storeName },
                ct: cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex,
                "Sotuvchi arizasi uchun admin bildirishnomasini yaratishda xato (seller {SellerId})",
                sellerId);
        }
    }
}
