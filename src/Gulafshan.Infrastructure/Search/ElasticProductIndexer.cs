using System.Net;
using System.Net.Http.Json;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Enums;
using Gulafshan.Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Gulafshan.Infrastructure.Search;

internal sealed class ElasticProductIndexer(
    IApplicationDbContext db,
    IHttpClientFactory httpClientFactory,
    IOptions<ElasticsearchSettings> settings)
    : IProductIndexer
{
    public async Task IndexAsync(Guid productId, CancellationToken cancellationToken)
    {
        // Global query filter o'chirilgan/soft-delete mahsulotni chiqarmaydi —
        // bunday holatda indexdan olib tashlaymiz.
        var data = await db.Products
            .AsNoTracking()
            .Where(p => p.Id == productId)
            .Select(p => new ProductProjection
            {
                Id = p.Id,
                Slug = p.Slug,
                Name = p.Name,
                Description = p.Description,
                StoreId = p.StoreId,
                StoreName = p.Store.Name,
                StoreSlug = p.Store.Slug,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name,
                CategoryNameRu = p.Category.NameRu,
                DefaultVariantId = p.Variants
                    .Where(v => v.IsDefault)
                    .Select(v => (Guid?)v.Id)
                    .FirstOrDefault(),
                ThumbnailUrl = p.Media
                    .Where(m => m.IsPrimary)
                    .Select(m => m.ThumbnailUrl)
                    .FirstOrDefault(),
                Price = p.Variants
                    .Where(v => v.IsDefault)
                    .Select(v => (decimal?)v.Price)
                    .FirstOrDefault(),
                CompareAtPrice = p.Variants
                    .Where(v => v.IsDefault)
                    .Select(v => v.CompareAtPrice)
                    .FirstOrDefault(),
                HeightCm = p.Variants
                    .Where(v => v.IsDefault)
                    .Select(v => v.HeightCm)
                    .FirstOrDefault(),
                MinPrice = p.Variants
                    .Where(v => v.IsActive)
                    .Select(v => (decimal?)v.Price)
                    .Min(),
                MaxPrice = p.Variants
                    .Where(v => v.IsActive)
                    .Select(v => (decimal?)v.Price)
                    .Max(),
                InStock = p.Variants
                    .Any(v => v.IsActive && v.StockQuantity - v.ReservedQuantity > 0),
                PotSizes = p.Variants
                    .Where(v => v.IsActive && v.PotSize != null)
                    .Select(v => v.PotSize!)
                    .Distinct()
                    .ToList(),
                AverageRating = p.AverageRating,
                ReviewCount = p.ReviewCount,
                ViewCount = p.ViewCount,
                SoldCount = p.SoldCount,
                IsFeatured = p.IsFeatured,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
                Difficulty = p.CareGuide != null ? (DifficultyLevel?)p.CareGuide.Difficulty : null,
                LightNeed = p.CareGuide != null ? (LightLevel?)p.CareGuide.LightNeed : null,
                Watering = p.CareGuide != null ? (WateringLevel?)p.CareGuide.Watering : null,
                Humidity = p.CareGuide != null ? (HumidityLevel?)p.CareGuide.Humidity : null,
                Toxicity = p.CareGuide != null ? (ToxicityLevel?)p.CareGuide.Toxicity : null
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (data is null)
        {
            await RemoveAsync(productId, cancellationToken);
            return;
        }

        var attributes = await ResolveAttributesAsync(productId, cancellationToken);
        var document = await BuildDocumentAsync(data, attributes, cancellationToken);

        var client = httpClientFactory.CreateClient(ElasticConstants.HttpClientName);
        var response = await client.PutAsync(
            $"/{settings.Value.ProductsIndex}/_doc/{productId}",
            JsonContent.Create(document, options: ElasticJson.Options),
            cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    public async Task RemoveAsync(Guid productId, CancellationToken cancellationToken)
    {
        var client = httpClientFactory.CreateClient(ElasticConstants.HttpClientName);
        var response = await client.DeleteAsync(
            $"/{settings.Value.ProductsIndex}/_doc/{productId}",
            cancellationToken);

        // 404 — hujjat allaqachon yo'q, bu xato emas.
        if (response.StatusCode != HttpStatusCode.NotFound)
            response.EnsureSuccessStatusCode();
    }

    private async Task<ProductSearchDocument> BuildDocumentAsync(
        ProductProjection p,
        List<ProductSearchAttribute> attributes,
        CancellationToken cancellationToken)
    {
        var price = p.Price ?? 0m;
        var compareAt = p.CompareAtPrice;
        var hasDiscount = compareAt.HasValue && compareAt.Value > price;
        var discountPercent = hasDiscount
            ? (int)Math.Round((compareAt!.Value - price) / compareAt.Value * 100)
            : 0;

        var (categoryIds, categoryNames) = await ResolveCategoryAncestorsAsync(p.CategoryId, cancellationToken);

        return new ProductSearchDocument
        {
            Id = p.Id,
            Slug = p.Slug,
            Name = p.Name,
            Description = p.Description,
            DefaultVariantId = p.DefaultVariantId,
            ThumbnailUrl = p.ThumbnailUrl,
            StoreId = p.StoreId,
            StoreName = p.StoreName,
            StoreSlug = p.StoreSlug,
            CategoryId = p.CategoryId,
            CategoryIds = categoryIds,
            CategoryNames = categoryNames,
            CategoryName = p.CategoryName,
            CategoryNameRu = p.CategoryNameRu,
            Price = price,
            CompareAtPrice = compareAt,
            HasDiscount = hasDiscount,
            DiscountPercent = discountPercent,
            MinPrice = p.MinPrice ?? price,
            MaxPrice = p.MaxPrice ?? price,
            AverageRating = (double)p.AverageRating,
            ReviewCount = p.ReviewCount,
            ViewCount = p.ViewCount,
            SoldCount = p.SoldCount,
            InStock = p.InStock,
            Difficulty = p.Difficulty?.ToString(),
            LightNeed = p.LightNeed?.ToString(),
            Watering = p.Watering?.ToString(),
            Humidity = p.Humidity?.ToString(),
            Toxicity = p.Toxicity?.ToString(),
            PetSafe = p.Toxicity == ToxicityLevel.Safe,
            PotSizes = p.PotSizes,
            HeightCm = p.HeightCm,
            Attributes = attributes,
            IsFeatured = p.IsFeatured,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        };
    }

    /// <summary>
    /// Mahsulotning filtrlanadigan (IsFilterable) atribut qiymatlarini slug bilan birga
    /// nested massiv sifatida qaytaradi.
    /// </summary>
    private async Task<List<ProductSearchAttribute>> ResolveAttributesAsync(
        Guid productId,
        CancellationToken cancellationToken)
    {
        return await db.ProductAttributeValues
            .AsNoTracking()
            .Where(v => v.ProductId == productId && v.CategoryAttribute.IsFilterable)
            .Select(v => new ProductSearchAttribute
            {
                Slug = v.CategoryAttribute.Slug,
                Value = v.Value
            })
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Kategoriya va uning barcha ota-bobolari ID + nomlari — ierarxik facet va text qidiruv uchun.
    /// </summary>
    private async Task<(List<Guid> Ids, List<string> Names)> ResolveCategoryAncestorsAsync(
        Guid categoryId,
        CancellationToken cancellationToken)
    {
        var links = await db.Categories
            .AsNoTracking()
            .Select(c => new { c.Id, c.ParentId, c.Name })
            .ToListAsync(cancellationToken);

        var parentOf = links.ToDictionary(c => c.Id, c => c.ParentId);
        var nameOf   = links.ToDictionary(c => c.Id, c => c.Name);

        var ids   = new List<Guid>();
        var names = new List<string>();
        Guid? current = categoryId;
        while (current is not null && !ids.Contains(current.Value))
        {
            ids.Add(current.Value);
            if (nameOf.TryGetValue(current.Value, out var name))
                names.Add(name);
            current = parentOf.GetValueOrDefault(current.Value);
        }

        return (ids, names);
    }

    private sealed class ProductProjection
    {
        public Guid Id { get; init; }
        public string Slug { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public string? Description { get; init; }
        public Guid StoreId { get; init; }
        public string StoreName { get; init; } = string.Empty;
        public string StoreSlug { get; init; } = string.Empty;
        public Guid CategoryId { get; init; }
        public string CategoryName { get; init; } = string.Empty;
        public string? CategoryNameRu { get; init; }
        public Guid? DefaultVariantId { get; init; }
        public string? ThumbnailUrl { get; init; }
        public decimal? Price { get; init; }
        public decimal? CompareAtPrice { get; init; }
        public float? HeightCm { get; init; }
        public decimal? MinPrice { get; init; }
        public decimal? MaxPrice { get; init; }
        public bool InStock { get; init; }
        public List<string> PotSizes { get; init; } = [];
        public decimal AverageRating { get; init; }
        public int ReviewCount { get; init; }
        public int ViewCount { get; init; }
        public int SoldCount { get; init; }
        public bool IsFeatured { get; init; }
        public DateTimeOffset CreatedAt { get; init; }
        public DateTimeOffset UpdatedAt { get; init; }
        public DifficultyLevel? Difficulty { get; init; }
        public LightLevel? LightNeed { get; init; }
        public WateringLevel? Watering { get; init; }
        public HumidityLevel? Humidity { get; init; }
        public ToxicityLevel? Toxicity { get; init; }
    }
}
