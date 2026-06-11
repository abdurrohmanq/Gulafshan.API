using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Cart.Queries.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Cart.Queries.PreviewCart;

internal sealed class PreviewCartQueryHandler(IApplicationDbContext db)
    : IRequestHandler<PreviewCartQuery, ErrorOr<IReadOnlyList<CartItemPreviewModel>>>
{
    public async Task<ErrorOr<IReadOnlyList<CartItemPreviewModel>>> Handle(
        PreviewCartQuery request,
        CancellationToken cancellationToken)
    {
        var variantIds = request.VariantIds.Distinct().ToList();

        var items = await db.ProductVariants
            .AsNoTracking()
            .Where(v => variantIds.Contains(v.Id))
            .Select(v => new CartItemPreviewModel
            {
                ProductVariantId = v.Id,
                ProductId = v.ProductId,
                ProductName = v.Product.Name,
                ProductSlug = v.Product.Slug,
                Sku = v.Sku,
                PotSize = v.PotSize,
                ThumbnailUrl = v.Product.Media
                    .Where(m => m.IsPrimary)
                    .Select(m => m.ThumbnailUrl)
                    .FirstOrDefault(),
                StoreId = v.Product.StoreId,
                StoreName = v.Product.Store.Name,
                UnitPrice = v.Price,
                CompareAtPrice = v.CompareAtPrice,
                AvailableQuantity = v.StockQuantity - v.ReservedQuantity,
                IsAvailable = v.IsActive && v.StockQuantity - v.ReservedQuantity > 0
            })
            .ToListAsync(cancellationToken);

        return items;
    }
}
