using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Orders.Commands.CancelOrder;

/// <summary>
/// Buyurtmani bekor qilish (jo'natishdan oldin). Stok bo'shatiladi; TO'LANGAN bo'lsa pul avtomatik
/// qaytadi (tovar qaytarish shart emas — jo'natilmagan) + seller daromadlari bekor qilinadi.
/// To'lanmagan bo'lsa to'lov Failed qilinadi. Yetkazilgandan keyin — bu emas, refund (return-first).
/// </summary>
internal sealed class CancelOrderCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    ICustomerContext customerContext,
    IPaymentRefundService refundService)
    : IRequestHandler<CancelOrderCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        CancelOrderCommand request,
        CancellationToken cancellationToken)
    {
        var order = await db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == request.Id, cancellationToken);

        if (order is null)
            return DomainErrors.Order.NotFound;

        if (!workContext.IsAdmin)
        {
            var customerId = await customerContext.GetCustomerIdAsync(cancellationToken);
            if (customerId != order.CustomerId)
                return DomainErrors.Order.Forbidden;
        }

        if (!order.CanBeCancelled)
            return DomainErrors.Order.CannotCancel;

        // Rezerv qilingan stokni qaytaramiz.
        var quantityByVariant = order.Items
            .GroupBy(i => i.VariantId)
            .ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));

        var variantIds = quantityByVariant.Keys.ToList();
        var variants = await db.ProductVariants
            .Where(v => variantIds.Contains(v.Id))
            .ToListAsync(cancellationToken);

        foreach (var variant in variants)
            variant.ReleaseReservation(quantityByVariant[variant.Id]);

        // To'lov holatiga qarab: to'langan bo'lsa pul qaytadi + earninglar bekor; aks holda to'lov Failed.
        var payment = await db.Payments
            .Where(p => p.OrderId == order.Id && p.Type == PaymentType.Payment)
            .OrderByDescending(p => p.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (payment is { Status: PaymentStatus.Paid })
        {
            var itemIds = order.Items.Select(i => i.Id).ToList();
            var earnings = await db.SellerEarnings
                .Where(e => itemIds.Contains(e.OrderItemId))
                .ToListAsync(cancellationToken);

            foreach (var earning in earnings)
            {
                var reverse = earning.Reverse();
                if (reverse.IsError)
                    return reverse.Errors;
            }

            // To'liq buyurtma summasini original to'lov usuli orqali qaytaramiz.
            var money = await refundService.RefundAsync(order.Id, order.Total, cancellationToken);
            if (money.IsError)
                return money.Errors;
        }
        else if (payment is not null)
        {
            payment.MarkFailed("Buyurtma bekor qilindi");
        }

        order.Cancel();
        await db.SaveChangesAsync(cancellationToken);

        return Result.Updated;
    }
}
