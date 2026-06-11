using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Cart.Commands.AddToCart;

internal sealed class AddToCartCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<AddToCartCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(
        AddToCartCommand request,
        CancellationToken cancellationToken)
    {
        var userId = workContext.UserId;
        if (userId == Guid.Empty)
            return DomainErrors.Auth.NotAuthenticated;

        var variant = await db.ProductVariants
            .AsNoTracking()
            .Where(v => v.Id == request.ProductVariantId)
            .Select(v => new
            {
                v.IsActive,
                Available = v.StockQuantity - v.ReservedQuantity
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (variant is null)
            return DomainErrors.Variant.NotFound;

        if (!variant.IsActive)
            return DomainErrors.Variant.NotActive;

        var existing = await db.CartItems
            .FirstOrDefaultAsync(
                c => c.UserId == userId && c.ProductVariantId == request.ProductVariantId,
                cancellationToken);

        // Savatdagi yangi umumiy miqdor mavjud stokdan oshmasligi kerak.
        var desiredQuantity = (existing?.Quantity ?? 0) + request.Quantity;
        if (desiredQuantity > variant.Available)
            return DomainErrors.Variant.InsufficientStock;

        if (existing is null)
            db.CartItems.Add(CartItem.Create(userId, request.ProductVariantId, request.Quantity));
        else
            existing.IncrementQuantity(request.Quantity);

        await db.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }
}
