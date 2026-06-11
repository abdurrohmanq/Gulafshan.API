using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Products.Commands.AdjustVariantStock;

internal sealed class AdjustVariantStockCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<AdjustVariantStockCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        AdjustVariantStockCommand request,
        CancellationToken cancellationToken)
    {
        var variant = await db.ProductVariants
            .Include(v => v.Product)
            .FirstOrDefaultAsync(v => v.Id == request.VariantId, cancellationToken);

        if (variant is null)
            return DomainErrors.Variant.NotFound;

        if (!workContext.IsAdmin && workContext.StoreId != variant.Product.StoreId)
            return DomainErrors.Variant.Forbidden;

        variant.AdjustStock(request.Quantity);
        // Stok ES'dagi inStock/minPrice'ga ta'sir qiladi — qayta indexlash.
        variant.Product.RequestReindex();

        await db.SaveChangesAsync(cancellationToken);

        return Result.Updated;
    }
}
