namespace Gulafshan.Infrastructure.Search;

/// <summary>
/// Elasticsearch'dagi mahsulot hujjati — denormalizatsiya qilingan read-model.
/// JSON'ga camelCase bo'lib seriallanadi (<see cref="ElasticJson.Options"/>).
/// </summary>
internal sealed class ProductSearchDocument
{
    public Guid Id { get; init; }
    public string Slug { get; init; } = string.Empty;

    // ─── Search (text) ───
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }

    /// <summary>Default variant Id — kartochkadan to'g'ridan-to'g'ri savatga qo'shish uchun.</summary>
    public Guid? DefaultVariantId { get; init; }

    // ─── Display ───
    public string? ThumbnailUrl { get; init; }
    public Guid StoreId { get; init; }
    public string StoreName { get; init; } = string.Empty;
    public string StoreSlug { get; init; } = string.Empty;

    // ─── Kategoriya (ierarxik facet) ───
    public Guid CategoryId { get; init; }
    public List<Guid> CategoryIds { get; init; } = [];
    public string CategoryName { get; init; } = string.Empty;
    public string? CategoryNameRu { get; init; }
    /// <summary>O'z kategoriyasi + barcha ota-kategoriyalar nomlari — ierarxik text qidiruv uchun.</summary>
    public List<string> CategoryNames { get; init; } = [];

    // ─── Narx ───
    public decimal Price { get; init; }
    public decimal? CompareAtPrice { get; init; }
    public bool HasDiscount { get; init; }
    public int DiscountPercent { get; init; }
    public decimal MinPrice { get; init; }
    public decimal MaxPrice { get; init; }

    // ─── Reyting + signal ───
    public double AverageRating { get; init; }
    public int ReviewCount { get; init; }
    public int ViewCount { get; init; }
    public int SoldCount { get; init; }

    // ─── Stok ───
    public bool InStock { get; init; }

    // ─── O'simlikka xos facetlar ───
    public string? Difficulty { get; init; }
    public string? LightNeed { get; init; }
    public string? Watering { get; init; }
    public string? Humidity { get; init; }
    public string? Toxicity { get; init; }
    public bool PetSafe { get; init; }
    public List<string> PotSizes { get; init; } = [];
    public float? HeightCm { get; init; }

    // ─── Dinamik kategoriya atributlari (EAV) — nested ───
    public List<ProductSearchAttribute> Attributes { get; init; } = [];

    // ─── Ranking + housekeeping ───
    public bool IsFeatured { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
}

/// <summary>ES'da nested atribut: filtr slug'i va qiymati (faqat IsFilterable).</summary>
internal sealed record ProductSearchAttribute
{
    public string Slug { get; init; } = string.Empty;
    public string Value { get; init; } = string.Empty;
}
