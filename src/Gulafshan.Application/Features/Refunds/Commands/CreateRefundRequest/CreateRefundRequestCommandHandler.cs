using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Gulafshan.Application.Features.Refunds.Commands.CreateRefundRequest;

internal sealed class CreateRefundRequestCommandHandler(
    IApplicationDbContext db,
    ICustomerContext customerContext,
    INotificationService notifications,
    ILogger<CreateRefundRequestCommandHandler> logger)
    : IRequestHandler<CreateRefundRequestCommand, ErrorOr<Guid>>
{
    public async Task<ErrorOr<Guid>> Handle(
        CreateRefundRequestCommand request,
        CancellationToken cancellationToken)
    {
        var customerId = await customerContext.GetCustomerIdAsync(cancellationToken);
        if (customerId is null)
            return DomainErrors.Auth.CustomerRequired;

        var item = await db.OrderItems
            .Where(i => i.Id == request.OrderItemId)
            .Select(i => new { i.TotalPrice, OrderCustomerId = i.Order.CustomerId })
            .FirstOrDefaultAsync(cancellationToken);

        if (item is null)
            return DomainErrors.Refund.OrderItemNotFound;

        if (item.OrderCustomerId != customerId.Value)
            return DomainErrors.Refund.Forbidden;

        // Refund FAQAT Held oynasida — yetkazilgan va hold muddati o'tmagan bo'lishi shart.
        var earning = await db.SellerEarnings
            .Where(e => e.OrderItemId == request.OrderItemId)
            .Select(e => new { e.Status, e.SellerId })
            .FirstOrDefaultAsync(cancellationToken);

        if (earning is null || earning.Status != EarningStatus.Held)
            return DomainErrors.Refund.WindowClosed;

        var alreadyRequested = await db.RefundRequests
            .AnyAsync(r => r.OrderItemId == request.OrderItemId && r.Status != RefundStatus.Rejected, cancellationToken);

        if (alreadyRequested)
            return DomainErrors.Refund.AlreadyRequested;

        var refund = RefundRequest.Create(
            request.OrderItemId, customerId.Value, earning.SellerId,
            request.Reason, request.Description, item.TotalPrice);

        db.RefundRequests.Add(refund);
        await db.SaveChangesAsync(cancellationToken);

        await NotifySellerAsync(earning.SellerId, refund.Id, cancellationToken);

        return refund.Id;
    }

    private async Task NotifySellerAsync(Guid sellerId, Guid refundId, CancellationToken cancellationToken)
    {
        try
        {
            var sellerUserId = await db.Sellers
                .Where(s => s.Id == sellerId)
                .Select(s => s.UserId)
                .FirstOrDefaultAsync(cancellationToken);

            if (sellerUserId == Guid.Empty)
                return;

            await notifications.CreateAsync(
                sellerUserId,
                NotificationType.RefundRequested,
                title: "Yangi qaytarish so'rovi",
                message: "Buyurtma bo'yicha refund so'rovi keldi",
                actionUrl: "/seller/refunds",
                relatedEntityId: refundId,
                ct: cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Refund uchun seller bildirishnomasini yaratishda xato ({RefundId})", refundId);
        }
    }
}
