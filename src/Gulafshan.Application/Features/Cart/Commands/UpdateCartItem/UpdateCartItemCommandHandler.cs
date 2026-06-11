using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Cart.Commands.UpdateCartItem;

internal sealed class UpdateCartItemCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<UpdateCartItemCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        UpdateCartItemCommand request,
        CancellationToken cancellationToken)
    {
        var userId = workContext.UserId;
        if (userId == Guid.Empty)
            return DomainErrors.Auth.NotAuthenticated;

        var item = await db.CartItems
            .FirstOrDefaultAsync(
                c => c.UserId == userId && c.ProductVariantId == request.ProductVariantId,
                cancellationToken);

        if (item is null)
            return DomainErrors.Cart.ItemNotFound;

        var available = await db.ProductVariants
            .Where(v => v.Id == request.ProductVariantId)
            .Select(v => v.StockQuantity - v.ReservedQuantity)
            .FirstOrDefaultAsync(cancellationToken);

        if (request.Quantity > available)
            return DomainErrors.Variant.InsufficientStock;

        item.UpdateQuantity(request.Quantity);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Updated;
    }
}
