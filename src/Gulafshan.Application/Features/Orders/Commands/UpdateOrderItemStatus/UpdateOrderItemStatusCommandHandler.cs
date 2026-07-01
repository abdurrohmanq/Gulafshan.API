using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Constants;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Gulafshan.Application.Features.Orders.Commands.UpdateOrderItemStatus;

internal sealed class UpdateOrderItemStatusCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    INotificationService notifications,
    ILogger<UpdateOrderItemStatusCommandHandler> logger)
    : IRequestHandler<UpdateOrderItemStatusCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        UpdateOrderItemStatusCommand request,
        CancellationToken cancellationToken)
    {
        var item = await db.OrderItems
            .FirstOrDefaultAsync(i => i.Id == request.OrderItemId, cancellationToken);

        if (item is null)
            return DomainErrors.OrderItem.NotFound;

        if (!workContext.IsAdmin && workContext.StoreId != item.StoreId)
            return DomainErrors.OrderItem.Forbidden;

        if (!IsValidTransition(item.Status, request.TargetStatus))
            return DomainErrors.OrderItem.InvalidStatusTransition;

        await ApplyTransitionAsync(item, request, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        await NotifyCustomerAsync(item, request.TargetStatus, cancellationToken);

        return Result.Updated;
    }

    /// <summary>Holat o'zgargach mijozga bildirishnoma (jo'natildi/yetkazildi va h.k.). Xatosi asosiy oqimni buzmaydi.</summary>
    private async Task NotifyCustomerAsync(
        OrderItem item, OrderItemStatus target, CancellationToken cancellationToken)
    {
        var type = MapNotification(target);
        if (type is null)
            return;

        try
        {
            var recipient = await db.Orders
                .Where(o => o.Id == item.OrderId)
                .Select(o => new { o.OrderNumber, o.Customer.UserId })
                .FirstOrDefaultAsync(cancellationToken);

            if (recipient is null || recipient.UserId == Guid.Empty)
                return;

            var (title, message) = BuildText(type.Value, recipient.OrderNumber, item.ProductName);

            await notifications.CreateAsync(
                recipient.UserId,
                type.Value,
                title,
                message,
                actionUrl: $"/orders/{item.OrderId}",
                relatedEntityId: item.OrderId,
                data: new Dictionary<string, string>
                {
                    ["orderNumber"] = recipient.OrderNumber,
                    ["productName"] = item.ProductName
                },
                ct: cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Buyurtma holati bildirishnomasida xato ({OrderItemId})", item.Id);
        }
    }

    private static NotificationType? MapNotification(OrderItemStatus status) => status switch
    {
        OrderItemStatus.Processing => NotificationType.OrderConfirmed,
        OrderItemStatus.Shipped => NotificationType.OrderShipped,
        OrderItemStatus.Delivered => NotificationType.OrderDelivered,
        OrderItemStatus.Cancelled => NotificationType.OrderCancelled,
        _ => null
    };

    // Til-neytral fallback matni — UI joriy tilda `notif.t.{type}` kalitlari bilan qayta render qiladi.
    private static (string Title, string Message) BuildText(
        NotificationType type, string orderNumber, string productName) => type switch
    {
        NotificationType.OrderConfirmed => ("Buyurtma tayyorlanmoqda", $"#{orderNumber} — \"{productName}\" tayyorlanmoqda"),
        NotificationType.OrderShipped => ("Buyurtma jo'natildi", $"#{orderNumber} — \"{productName}\" yo'lga chiqdi"),
        NotificationType.OrderDelivered => ("Buyurtma yetkazildi", $"#{orderNumber} — \"{productName}\" yetkazildi"),
        NotificationType.OrderCancelled => ("Buyurtma bekor qilindi", $"#{orderNumber} — \"{productName}\" bekor qilindi"),
        _ => ("Buyurtma holati", $"#{orderNumber}")
    };

    private async Task ApplyTransitionAsync(
        OrderItem item,
        UpdateOrderItemStatusCommand request,
        CancellationToken cancellationToken)
    {
        switch (request.TargetStatus)
        {
            case OrderItemStatus.Processing:
                item.StartProcessing();
                break;

            case OrderItemStatus.Shipped:
                item.Ship(request.TrackingNumber ?? string.Empty);
                break;

            case OrderItemStatus.Delivered:
                item.MarkDelivered();
                // Yetkazildi — stokdan ham, rezervdan ham ayiramiz.
                await AdjustVariantAsync(item, v => v.ConfirmSale(item.Quantity), cancellationToken);
                // Seller daromadi hold davriga o'tadi (refund oynasi ochiladi).
                await StartEarningHoldAsync(item.Id, cancellationToken);
                break;

            case OrderItemStatus.Cancelled:
                item.Cancel();
                // Bekor qilindi — rezervni bo'shatamiz.
                await AdjustVariantAsync(item, v => v.ReleaseReservation(item.Quantity), cancellationToken);
                break;
        }
    }

    private async Task StartEarningHoldAsync(Guid orderItemId, CancellationToken cancellationToken)
    {
        var earning = await db.SellerEarnings
            .FirstOrDefaultAsync(e => e.OrderItemId == orderItemId, cancellationToken);

        earning?.StartHoldPeriod(PlatformConstants.DefaultHoldPeriodDays);
    }

    private async Task AdjustVariantAsync(
        OrderItem item,
        Action<ProductVariant> adjust,
        CancellationToken cancellationToken)
    {
        var variant = await db.ProductVariants
            .FirstOrDefaultAsync(v => v.Id == item.VariantId, cancellationToken);

        if (variant is not null)
            adjust(variant);
    }

    private static bool IsValidTransition(OrderItemStatus current, OrderItemStatus target)
        => (current, target) switch
        {
            (OrderItemStatus.Pending, OrderItemStatus.Processing) => true,
            (OrderItemStatus.Pending, OrderItemStatus.Cancelled) => true,
            (OrderItemStatus.Processing, OrderItemStatus.Shipped) => true,
            (OrderItemStatus.Processing, OrderItemStatus.Cancelled) => true,
            (OrderItemStatus.Shipped, OrderItemStatus.Delivered) => true,
            _ => false
        };
}
