using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Constants;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Gulafshan.Application.Common.Services;

internal sealed class PaymentConfirmationService(
    IApplicationDbContext db,
    INotificationService notifications,
    ILogger<PaymentConfirmationService> logger)
    : IPaymentConfirmationService
{
    public async Task ConfirmAsync(Payment payment, string externalTransactionId, CancellationToken cancellationToken)
    {
        if (payment.Status != PaymentStatus.Pending)
            return;

        payment.MarkCompleted(externalTransactionId);
        payment.Order.ConfirmPayment(payment.Method.ToString());

        // To'lov tasdiqlandi — har OrderItem uchun seller daromadi (Pending; yetkazilishni kutadi).
        await CreateEarningsAsync(payment.OrderId, cancellationToken);
    }

    public void Cancel(Payment payment, string reason)
    {
        if (payment.Status == PaymentStatus.Pending)
            payment.MarkFailed(reason);

        if (payment.Order.CanBeCancelled)
            payment.Order.Cancel();
    }

    public async Task NotifyNewOrderAsync(Guid orderId, CancellationToken cancellationToken)
    {
        try
        {
            var orderNumber = await db.Orders
                .Where(o => o.Id == orderId)
                .Select(o => o.OrderNumber)
                .FirstOrDefaultAsync(cancellationToken);
            if (string.IsNullOrEmpty(orderNumber))
                return;

            var itemsPerStore = await db.OrderItems
                .Where(i => i.OrderId == orderId)
                .GroupBy(i => i.StoreId)
                .Select(g => new { StoreId = g.Key, Count = g.Count() })
                .ToListAsync(cancellationToken);

            var storeIds = itemsPerStore.Select(x => x.StoreId).ToList();
            var sellers = await db.Sellers
                .Where(s => storeIds.Contains(s.StoreId))
                .Select(s => new { s.StoreId, s.UserId })
                .ToListAsync(cancellationToken);

            var countByStore = itemsPerStore.ToDictionary(x => x.StoreId, x => x.Count);
            foreach (var seller in sellers)
            {
                if (seller.UserId == Guid.Empty)
                    continue;

                var count = countByStore[seller.StoreId];
                await notifications.CreateAsync(
                    seller.UserId,
                    NotificationType.NewOrder,
                    title: "Yangi buyurtma",
                    message: $"#{orderNumber} — {count} ta mahsulot",
                    actionUrl: "/seller/orders",
                    relatedEntityId: orderId,
                    data: new Dictionary<string, string>
                    {
                        ["orderNumber"] = orderNumber,
                        ["itemCount"] = count.ToString()
                    },
                    ct: cancellationToken);
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Yangi buyurtma bildirishnomasida xato ({OrderId})", orderId);
        }
    }

    private async Task CreateEarningsAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var items = await db.OrderItems
            .Where(i => i.OrderId == orderId)
            .Select(i => new { i.Id, i.StoreId, i.TotalPrice })
            .ToListAsync(cancellationToken);

        if (items.Count == 0)
            return;

        var storeIds = items.Select(i => i.StoreId).Distinct().ToList();
        var sellerByStore = await db.Sellers
            .Where(s => storeIds.Contains(s.StoreId))
            .Select(s => new { s.StoreId, s.Id })
            .ToDictionaryAsync(s => s.StoreId, s => s.Id, cancellationToken);

        var earnings = items
            .Where(i => sellerByStore.ContainsKey(i.StoreId))
            .Select(i => SellerEarning.Create(
                sellerByStore[i.StoreId], i.Id, i.TotalPrice, PlatformConstants.DefaultCommissionRate))
            .ToList();

        db.SellerEarnings.AddRange(earnings);  // bulk — bitta SaveChanges (chaqiruvchi saqlaydi)
    }
}
