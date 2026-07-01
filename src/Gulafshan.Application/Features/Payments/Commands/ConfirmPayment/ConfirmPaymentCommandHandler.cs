using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Constants;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Payments.Commands.ConfirmPayment;

internal sealed class ConfirmPaymentCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<ConfirmPaymentCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        ConfirmPaymentCommand request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        var payment = await db.Payments
            .Include(p => p.Order)
            .FirstOrDefaultAsync(p => p.Id == request.PaymentId, cancellationToken);

        if (payment is null)
            return DomainErrors.Payment.NotFound;

        if (payment.Status != PaymentStatus.Pending)
            return DomainErrors.Payment.AlreadyProcessed;

        payment.MarkCompleted(request.ExternalTransactionId ?? string.Empty);
        payment.Order.ConfirmPayment(payment.Method.ToString());

        // To'lov tasdiqlandi — har OrderItem uchun seller daromadi (Pending; yetkazilishni kutadi).
        await CreateEarningsAsync(payment.OrderId, cancellationToken);

        await db.SaveChangesAsync(cancellationToken);

        return Result.Updated;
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

        db.SellerEarnings.AddRange(earnings);  // bulk — bitta SaveChanges
    }
}
