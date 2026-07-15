using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Products.Search;

/// <summary>
/// Mahsulotlarni Elasticsearch orqali qidirish/browse qilish. Marketplace dashboard'i
/// va qidiruv natijalari uchun. Postgres'dagi list query (GetProducts) admin paneli uchun qoladi.
/// </summary>
public sealed record SearchProductsQuery : IRequest<ErrorOr<ProductSearchResult>>
{
    public string? Text { get; init; }
    public Guid? CategoryId { get; init; }
    public Guid? StoreId { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public bool InStockOnly { get; init; }
    public bool PetSafeOnly { get; init; }
    public string? Difficulty { get; init; }
    public string? LightNeed { get; init; }
    public string? Watering { get; init; }
    public double? MinRating { get; init; }
    public bool FeaturedOnly { get; init; }

    /// <summary>Faqat kamida bir marta sotilgan mahsulotlar (best-seller bo'limi uchun).</summary>
    public bool SoldOnly { get; init; }

    /// <summary>Dinamik atribut filtrlari: slug → tanlangan qiymatlar.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> Attributes { get; init; }
        = new Dictionary<string, IReadOnlyList<string>>();

    /// <summary>Faqat shu mahsulot Id'lari (sevimlilar sahifasi). Bo'sh bo'lsa — filtrsiz.</summary>
    public IReadOnlyList<Guid> Ids { get; init; } = [];

    public ProductSortOption Sort { get; init; } = ProductSortOption.Relevance;
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 24;
}
