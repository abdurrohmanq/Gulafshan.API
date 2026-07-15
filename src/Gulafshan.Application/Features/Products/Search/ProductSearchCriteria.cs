namespace Gulafshan.Application.Features.Products.Search;

/// <summary>
/// Elasticsearch qidiruv xizmatiga uzatiladigan mezonlar. MediatR query'dan ajratilgan
/// toza kontrakt — qidiruv xizmati MediatR'ga bog'liq emas.
/// </summary>
public sealed record ProductSearchCriteria
{
    /// <summary>Erkin matnli qidiruv so'zi (nom, tavsif, kategoriya bo'yicha).</summary>
    public string? Text { get; init; }

    /// <summary>Kategoriya filtri — shu kategoriya va uning barcha avlodlari.</summary>
    public Guid? CategoryId { get; init; }

    public Guid? StoreId { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public bool InStockOnly { get; init; }

    /// <summary>Faqat uy hayvonlariga xavfsiz (toksik bo'lmagan) o'simliklar.</summary>
    public bool PetSafeOnly { get; init; }

    /// <summary>Parvarish qiyinligi: Beginner / Intermediate / Expert.</summary>
    public string? Difficulty { get; init; }

    /// <summary>Yorug'lik talabi: FullSun / PartialShade / IndirectLight / LowLight.</summary>
    public string? LightNeed { get; init; }

    /// <summary>Sug'orish: Daily / TwiceAWeek / Weekly / Biweekly / Monthly.</summary>
    public string? Watering { get; init; }

    public double? MinRating { get; init; }
    public bool FeaturedOnly { get; init; }

    /// <summary>Faqat kamida bir marta sotilgan mahsulotlar (best-seller bo'limi uchun).</summary>
    public bool SoldOnly { get; init; }

    /// <summary>
    /// Dinamik kategoriya-atribut filtrlari: slug → tanlangan qiymatlar.
    /// Masalan { "flower-color": ["Qizil","Oq"], "material": ["Keramika"] }.
    /// Turli atributlar AND, bir atribut ichidagi qiymatlar OR.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> Attributes { get; init; }
        = new Dictionary<string, IReadOnlyList<string>>();

    /// <summary>
    /// Faqat shu mahsulot Id'lari bilan cheklash (sevimlilar sahifasi kabi). Bo'sh bo'lsa — filtrsiz.
    /// </summary>
    public IReadOnlyList<Guid> Ids { get; init; } = [];

    public ProductSortOption Sort { get; init; } = ProductSortOption.Relevance;
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 24;
}
