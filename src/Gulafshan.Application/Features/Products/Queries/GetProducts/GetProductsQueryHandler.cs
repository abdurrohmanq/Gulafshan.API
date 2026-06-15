using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Products.Queries.Models;
using Gulafshan.Domain.Entities;
using Gulafshan.Paging;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Products.Queries.GetProducts;

internal sealed class GetProductsQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetProductsQuery, ErrorOr<PagedList<ProductModel>>>
{
    public async Task<ErrorOr<PagedList<ProductModel>>> Handle(
        GetProductsQuery request,
        CancellationToken cancellationToken)
    {
        var query = db.Products.AsNoTracking();

        // Narx oralig'i — asosiy variant narxi bo'yicha (generik filter Product entity'da narxni ko'rmaydi).
        if (request.MinPrice is not null)
            query = query.Where(p => p.Variants.Any(v => v.IsDefault && v.Price >= request.MinPrice));
        if (request.MaxPrice is not null)
            query = query.Where(p => p.Variants.Any(v => v.IsDefault && v.Price <= request.MaxPrice));

        var result = await query
            .ToPagedListAsync<Product, ProductModel>(
                request,
                q => q.Select(p => new ProductModel
                {
                    Id = p.Id,
                    StoreId = p.StoreId,
                    StoreName = p.Store.Name,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category.Name,
                    Name = p.Name,
                    Slug = p.Slug,
                    ShortDescription = p.ShortDescription,
                    Price = p.Variants
                        .Where(v => v.IsDefault)
                        .Select(v => (decimal?)v.Price)
                        .FirstOrDefault(),
                    CompareAtPrice = p.Variants
                        .Where(v => v.IsDefault)
                        .Select(v => v.CompareAtPrice)
                        .FirstOrDefault(),
                    IsInStock = p.Variants
                        .Any(v => v.IsActive && v.StockQuantity - v.ReservedQuantity > 0),
                    ThumbnailUrl = p.Media
                        .Where(m => m.IsPrimary)
                        .Select(m => m.ThumbnailUrl)
                        .FirstOrDefault(),
                    AverageRating = p.AverageRating,
                    ReviewCount = p.ReviewCount,
                    IsFeatured = p.IsFeatured
                }));

        return result;
    }
}
