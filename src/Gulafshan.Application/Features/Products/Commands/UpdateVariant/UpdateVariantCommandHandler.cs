using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Products.Commands.UpdateVariant;

internal sealed class UpdateVariantCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<UpdateVariantCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        UpdateVariantCommand request,
        CancellationToken cancellationToken)
    {
        var variant = await db.ProductVariants
            .Include(v => v.Product)
            .FirstOrDefaultAsync(v => v.Id == request.VariantId, cancellationToken);

        if (variant is null)
            return DomainErrors.Variant.NotFound;

        if (!workContext.IsAdmin && workContext.StoreId != variant.Product.StoreId)
            return DomainErrors.Variant.Forbidden;

        variant.Update(
            request.Price,
            request.CompareAtPrice,
            request.StockQuantity,
            request.PotSize,
            request.HeightCm,
            request.AgeMonths);

        variant.Product.RequestReindex();
        await db.SaveChangesAsync(cancellationToken);

        return Result.Updated;
    }
}
