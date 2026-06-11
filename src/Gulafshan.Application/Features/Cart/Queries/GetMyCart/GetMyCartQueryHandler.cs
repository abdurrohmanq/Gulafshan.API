using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Cart.Queries.Models;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Cart.Queries.GetMyCart;

internal sealed class GetMyCartQueryHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<GetMyCartQuery, ErrorOr<CartModel>>
{
    public async Task<ErrorOr<CartModel>> Handle(
        GetMyCartQuery request,
        CancellationToken cancellationToken)
    {
        var userId = workContext.UserId;
        if (userId == Guid.Empty)
            return DomainErrors.Auth.NotAuthenticated;

        // Bitta proyeksiyali so'rov — variant/product/store/media navigatsiyalari orqali.
        var items = await db.CartItems
            .AsNoTracking()
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.AddedAtUtc)
            .Select(c => new CartItemModel
            {
                ProductVariantId = c.ProductVariantId,
                ProductId = c.ProductVariant.ProductId,
                ProductName = c.ProductVariant.Product.Name,
                ProductSlug = c.ProductVariant.Product.Slug,
                Sku = c.ProductVariant.Sku,
                PotSize = c.ProductVariant.PotSize,
                ThumbnailUrl = c.ProductVariant.Product.Media
                    .Where(m => m.IsPrimary)
                    .Select(m => m.ThumbnailUrl)
                    .FirstOrDefault(),
                StoreId = c.ProductVariant.Product.StoreId,
                StoreName = c.ProductVariant.Product.Store.Name,
                UnitPrice = c.ProductVariant.Price,
                CompareAtPrice = c.ProductVariant.CompareAtPrice,
                Quantity = c.Quantity,
                LineTotal = c.ProductVariant.Price * c.Quantity,
                AvailableQuantity = c.ProductVariant.StockQuantity - c.ProductVariant.ReservedQuantity,
                IsAvailable = c.ProductVariant.IsActive
                    && c.ProductVariant.StockQuantity - c.ProductVariant.ReservedQuantity >= c.Quantity
            })
            .ToListAsync(cancellationToken);

        return new CartModel
        {
            Items = items,
            LineCount = items.Count,
            TotalQuantity = items.Sum(i => i.Quantity),
            Subtotal = items.Sum(i => i.LineTotal),
            HasUnavailableItems = items.Any(i => !i.IsAvailable)
        };
    }
}
