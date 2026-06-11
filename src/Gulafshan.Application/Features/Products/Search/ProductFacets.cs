namespace Gulafshan.Application.Features.Products.Search;

/// <summary>Bitta facet qiymati va unga tegishli mahsulotlar soni.</summary>
public sealed record FacetBucket(string Key, long Count);

public sealed record PriceRangeFacet(decimal Min, decimal Max);

/// <summary>
/// Qidiruv natijasi bo'yicha facetlar (aggregations) — chap paneldagi filtrlar uchun.
/// </summary>
public sealed record ProductFacets
{
    public IReadOnlyList<FacetBucket> Categories { get; init; } = [];
    public IReadOnlyList<FacetBucket> Difficulty { get; init; } = [];
    public IReadOnlyList<FacetBucket> LightNeed { get; init; } = [];
    public IReadOnlyList<FacetBucket> Watering { get; init; } = [];
    public PriceRangeFacet? PriceRange { get; init; }
    public long PetSafeCount { get; init; }
    public long InStockCount { get; init; }

    /// <summary>
    /// Dinamik kategoriya-atribut facetlari: slug → (qiymat, soni). Joriy natija bo'yicha
    /// mavjud filtrlarni frontend paneli avtomatik chizadi.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<FacetBucket>> Attributes { get; init; }
        = new Dictionary<string, IReadOnlyList<FacetBucket>>();
}
