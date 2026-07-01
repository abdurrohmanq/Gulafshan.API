using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Constants;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Orders.Commands.UpdateOrderItemStatus;

internal sealed class UpdateOrderItemStatusCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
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

        return Result.Updated;
    }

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
