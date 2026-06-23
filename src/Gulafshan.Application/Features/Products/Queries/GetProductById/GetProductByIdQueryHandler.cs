using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Products.Queries.Models;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Products.Queries.GetProductById;

internal sealed class GetProductByIdQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetProductByIdQuery, ErrorOr<ProductDetailsModel>>
{
    public async Task<ErrorOr<ProductDetailsModel>> Handle(
        GetProductByIdQuery request,
        CancellationToken cancellationToken)
    {
        var product = await db.Products
            .AsNoTracking()
            .Where(p => p.Id == request.Id)
            .Select(p => new ProductDetailsModel
            {
                Id = p.Id,
                StoreId = p.StoreId,
                StoreName = p.Store.Name,
                StoreSlug = p.Store.Slug,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name,
                CategorySlug = p.Category.Slug,
                Name = p.Name,
                Slug = p.Slug,
                Description = p.Description,
                ShortDescription = p.ShortDescription,
                AverageRating = p.AverageRating,
                ReviewCount = p.ReviewCount,
                ViewCount = p.ViewCount,
                IsFeatured = p.IsFeatured,
                CreatedAt = p.CreatedAt,
                CareGuide = p.CareGuide == null
                    ? null
                    : new CareGuideModel
                    {
                        Watering = p.CareGuide.Watering,
                        LightNeed = p.CareGuide.LightNeed,
                        Humidity = p.CareGuide.Humidity,
                        Difficulty = p.CareGuide.Difficulty,
                        Toxicity = p.CareGuide.Toxicity,
                        TemperatureRange = p.CareGuide.TemperatureRange,
                        SoilType = p.CareGuide.SoilType,
                        AdditionalNotes = p.CareGuide.AdditionalNotes
                    },
                Media = p.Media
                    .OrderBy(m => m.SortOrder)
                    .Select(m => new ProductMediaModel
                    {
                        Id = m.Id,
                        VariantId = m.VariantId,
                        Type = m.Type,
                        OriginalUrl = m.OriginalUrl,
                        MediumUrl = m.MediumUrl,
                        ThumbnailUrl = m.ThumbnailUrl,
                        AltText = m.AltText,
                        Width = m.Width,
                        Height = m.Height,
                        DurationSeconds = m.DurationSeconds,
                        SortOrder = m.SortOrder,
                        IsPrimary = m.IsPrimary
                    })
                    .ToList(),
                Variants = p.Variants
                    .OrderByDescending(v => v.IsDefault)
                    .Select(v => new ProductVariantModel
                    {
                        Id = v.Id,
                        Sku = v.Sku,
                        Price = v.Price,
                        CompareAtPrice = v.CompareAtPrice,
                        StockQuantity = v.StockQuantity,
                        ReservedQuantity = v.ReservedQuantity,
                        AvailableQuantity = v.StockQuantity - v.ReservedQuantity,
                        PotSize = v.PotSize,
                        HeightCm = v.HeightCm,
                        AgeMonths = v.AgeMonths,
                        IsDefault = v.IsDefault,
                        IsActive = v.IsActive
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (product is null)
            return DomainErrors.Product.NotFound;

        return product;
    }
}
