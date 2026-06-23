namespace Gulafshan.Application.Features.Products.Search;

/// <summary>
/// Qidiruv natijasi kartochkasi — to'liq Elasticsearch hujjatidan olinadi,
/// Postgres'ga qaytib murojaat qilinmaydi.
/// </summary>
public sealed record ProductSearchModel
{
    public Guid Id { get; init; }
    public string Slug { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string? ThumbnailUrl { get; init; }

    public Guid StoreId { get; init; }
    public string StoreName { get; init; } = string.Empty;
    public string StoreSlug { get; init; } = string.Empty;

    public Guid CategoryId { get; init; }
    public string CategoryName { get; init; } = string.Empty;

    /// <summary>Default variant Id — kartochkadan to'g'ridan-to'g'ri savatga qo'shish uchun.</summary>
    public Guid? DefaultVariantId { get; init; }

    /// <summary>Default variant narxi — ko'rsatish uchun.</summary>
    public decimal Price { get; init; }
    public decimal? CompareAtPrice { get; init; }
    public bool HasDiscount { get; init; }
    public int DiscountPercent { get; init; }

    /// <summary>Barcha aktiv variantlar bo'yicha eng arzon narx — saralash/filtr uchun.</summary>
    public decimal MinPrice { get; init; }

    public double AverageRating { get; init; }
    public int ReviewCount { get; init; }

    public bool InStock { get; init; }
    public bool IsFeatured { get; init; }
    public bool PetSafe { get; init; }
    public string? Difficulty { get; init; }
}
