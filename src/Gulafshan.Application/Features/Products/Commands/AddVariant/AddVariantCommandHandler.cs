using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Products.Commands.AddVariant;

internal sealed class AddVariantCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<AddVariantCommand, ErrorOr<Guid>>
{
    public async Task<ErrorOr<Guid>> Handle(
        AddVariantCommand request,
        CancellationToken cancellationToken)
    {
        // Product'ni tracked yuklaymiz — egalik tekshiruvi + ES qayta indexlash uchun.
        var product = await db.Products
            .FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken);

        if (product is null)
            return DomainErrors.Product.NotFound;

        if (!workContext.IsAdmin && workContext.StoreId != product.StoreId)
            return DomainErrors.Product.Forbidden;

        if (!string.IsNullOrWhiteSpace(request.Sku))
        {
            var skuTaken = await db.ProductVariants.AnyAsync(
                v => v.ProductId == request.ProductId && v.Sku == request.Sku,
                cancellationToken);

            if (skuTaken)
                return DomainErrors.Variant.SkuAlreadyExists;
        }

        var variant = ProductVariant.Create(
            request.ProductId,
            request.Sku,
            request.Price,
            request.CompareAtPrice,
            request.StockQuantity,
            request.PotSize,
            request.HeightCm,
            request.AgeMonths);

        db.ProductVariants.Add(variant);
        product.RequestReindex();

        await db.SaveChangesAsync(cancellationToken);

        return variant.Id;
    }
}
