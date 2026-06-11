using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Orders.Commands.CancelOrder;

internal sealed class CancelOrderCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    ICustomerContext customerContext)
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

        order.Cancel();
        await db.SaveChangesAsync(cancellationToken);

        return Result.Updated;
    }
}
