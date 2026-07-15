using System.Net.Http.Json;
using System.Text.Json;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Products.Search;
using Gulafshan.Infrastructure.Settings;
using Gulafshan.Paging;
using Microsoft.Extensions.Options;

namespace Gulafshan.Infrastructure.Search;

internal sealed class ElasticProductSearchService(
    IHttpClientFactory httpClientFactory,
    IOptions<ElasticsearchSettings> settings)
    : IProductSearchService
{
    private static readonly string[] TextFields =
        ["name^3", "categoryName^2", "categoryNameRu^2", "categoryNames^1.5", "storeName^1.5", "description"];

    public async Task<ProductSearchResult> SearchAsync(
        ProductSearchCriteria criteria,
        CancellationToken cancellationToken)
    {
        var body = BuildQuery(criteria);

        var client = httpClientFactory.CreateClient(ElasticConstants.HttpClientName);
        var response = await client.PostAsync(
            $"/{settings.Value.ProductsAlias}/_search",
            JsonContent.Create(body, options: ElasticJson.Options),
            cancellationToken);

        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var json = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

        return Parse(json.RootElement);
    }

    public async Task<ProductSearchResult> SearchSimilarAsync(
        Guid productId,
        int size,
        CancellationToken cancellationToken)
    {
        var body = BuildSimilarQuery(productId, size);

        var client = httpClientFactory.CreateClient(ElasticConstants.HttpClientName);
        var response = await client.PostAsync(
            $"/{settings.Value.ProductsAlias}/_search",
            JsonContent.Create(body, options: ElasticJson.Options),
            cancellationToken);

        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var json = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

        return Parse(json.RootElement);
    }

    // ─────────────────────────── Query qurish ───────────────────────────

    /// <summary>"more_like_this" — mahsulotning o'zini urug' (seed) qilib, o'xshashlarini topadi.</summary>
    private Dictionary<string, object?> BuildSimilarQuery(Guid productId, int size)
    {
        var id = productId.ToString();
        return new Dictionary<string, object?>
        {
            ["size"] = size,
            ["query"] = new Dictionary<string, object>
            {
                ["bool"] = new Dictionary<string, object>
                {
                    ["must"] = new Dictionary<string, object>
                    {
                        ["more_like_this"] = new Dictionary<string, object>
                        {
                            ["fields"] = new[] { "name", "description", "categoryName", "categoryNames" },
                            ["like"] = new List<object>
                            {
                                new Dictionary<string, object>
                                {
                                    ["_index"] = settings.Value.ProductsAlias,
                                    ["_id"] = id
                                }
                            },
                            ["min_term_freq"] = 1,
                            ["min_doc_freq"] = 1,
                            ["max_query_terms"] = 25,
                            ["minimum_should_match"] = "20%"
                        }
                    },
                    // Urug' mahsulotning o'zini natijadan chiqaramiz.
                    ["must_not"] = new List<object>
                    {
                        new Dictionary<string, object>
                        {
                            ["ids"] = new Dictionary<string, object> { ["values"] = new[] { id } }
                        }
                    }
                }
            }
        };
    }

    private static Dictionary<string, object?> BuildQuery(ProductSearchCriteria c)
    {
        var filters = new List<object>();
        AddTermIf(filters, "categoryIds", c.CategoryId);
        AddTermIf(filters, "storeId", c.StoreId);
        AddTermIf(filters, "difficulty", c.Difficulty);
        AddTermIf(filters, "lightNeed", c.LightNeed);
        AddTermIf(filters, "watering", c.Watering);

        if (c.InStockOnly)
            filters.Add(Term("inStock", true));
        if (c.PetSafeOnly)
            filters.Add(Term("petSafe", true));
        if (c.FeaturedOnly)
            filters.Add(Term("isFeatured", true));
        if (c.SoldOnly)
            filters.Add(Range("soldCount", gte: 1));
        if (c.MinRating is { } minRating)
            filters.Add(Range("averageRating", gte: minRating));
        if (c.MinPrice is not null || c.MaxPrice is not null)
            filters.Add(Range("minPrice", gte: c.MinPrice, lte: c.MaxPrice));

        // Faqat berilgan Id'lar bilan cheklash (sevimlilar sahifasi).
        if (c.Ids.Count > 0)
            filters.Add(new Dictionary<string, object>
            {
                ["ids"] = new Dictionary<string, object>
                {
                    ["values"] = c.Ids.Select(id => id.ToString()).ToArray()
                }
            });

        // Dinamik atribut filtrlari (nested): turli slug AND, qiymatlar OR.
        foreach (var (slug, values) in c.Attributes)
        {
            if (values.Count > 0)
                filters.Add(NestedAttributeFilter(slug, values));
        }

        var hasText = !string.IsNullOrWhiteSpace(c.Text);
        object must = hasText
            ? new Dictionary<string, object>
            {
                ["bool"] = new Dictionary<string, object>
                {
                    ["should"] = new List<object>
                    {
                        // To'liq so'z + fuzziness; operator:and — barcha tokenlar mos kelishi shart
                        new Dictionary<string, object>
                        {
                            ["multi_match"] = new Dictionary<string, object>
                            {
                                ["query"]     = c.Text!,
                                ["fields"]    = TextFields,
                                ["fuzziness"] = "AUTO",
                                ["type"]      = "best_fields",
                                ["operator"]  = "and",
                                ["boost"]     = 2
                            }
                        },
                        // Prefiks — "ver" → "Verbena", "spa" → "Spatifillum"
                        new Dictionary<string, object>
                        {
                            ["multi_match"] = new Dictionary<string, object>
                            {
                                ["query"]          = c.Text!,
                                ["fields"]         = TextFields,
                                ["type"]           = "phrase_prefix",
                                ["max_expansions"] = 15
                            }
                        }
                    },
                    ["minimum_should_match"] = 1
                }
            }
            : new Dictionary<string, object> { ["match_all"] = new Dictionary<string, object>() };

        return new Dictionary<string, object?>
        {
            ["track_total_hits"] = true,
            ["from"] = (c.Page - 1) * c.PageSize,
            ["size"] = c.PageSize,
            ["query"] = new Dictionary<string, object>
            {
                ["bool"] = new Dictionary<string, object>
                {
                    ["must"] = must,
                    ["filter"] = filters
                }
            },
            ["sort"] = BuildSort(c.Sort, hasText),
            ["aggs"] = BuildAggregations()
        };
    }

    private static List<object> BuildSort(ProductSortOption sort, bool hasText) => sort switch
    {
        ProductSortOption.PriceAsc => [SortBy("minPrice", "asc")],
        ProductSortOption.PriceDesc => [SortBy("minPrice", "desc")],
        ProductSortOption.RatingDesc => [SortBy("averageRating", "desc"), SortBy("reviewCount", "desc")],
        ProductSortOption.Newest => [SortBy("createdAt", "desc")],
        // "Ko'p sotilganlar" — sotuv soni bo'yicha, ko'rish soni teng holatda yordamchi.
        ProductSortOption.Popular => [SortBy("soldCount", "desc"), SortBy("viewCount", "desc")],
        _ => hasText
            ? [SortBy("_score", "desc")]
            : [SortBy("isFeatured", "desc"), SortBy("soldCount", "desc")]
    };

    private static Dictionary<string, object> BuildAggregations() => new()
    {
        ["categories"] = Terms("categoryId", 50),
        ["difficulty"] = Terms("difficulty", 10),
        ["lightNeed"] = Terms("lightNeed", 10),
        ["watering"] = Terms("watering", 10),
        ["priceStats"] = new Dictionary<string, object>
        {
            ["stats"] = new Dictionary<string, object> { ["field"] = "minPrice" }
        },
        ["petSafe"] = new Dictionary<string, object> { ["filter"] = Term("petSafe", true) },
        ["inStock"] = new Dictionary<string, object> { ["filter"] = Term("inStock", true) },
        // Dinamik atribut facetlari (nested): slug → qiymatlar + soni.
        ["attributes"] = new Dictionary<string, object>
        {
            ["nested"] = new Dictionary<string, object> { ["path"] = "attributes" },
            ["aggs"] = new Dictionary<string, object>
            {
                ["by_slug"] = new Dictionary<string, object>
                {
                    ["terms"] = new Dictionary<string, object> { ["field"] = "attributes.slug", ["size"] = 50 },
                    ["aggs"] = new Dictionary<string, object>
                    {
                        ["by_value"] = new Dictionary<string, object>
                        {
                            ["terms"] = new Dictionary<string, object> { ["field"] = "attributes.value", ["size"] = 50 }
                        }
                    }
                }
            }
        }
    };

    // ─────────────────────────── Javobni parse qilish ───────────────────────────

    private static ProductSearchResult Parse(JsonElement root)
    {
        var items = new List<ProductSearchModel>();
        var total = 0;

        if (root.TryGetProperty("hits", out var hitsRoot))
        {
            total = hitsRoot.GetProperty("total").GetProperty("value").GetInt32();

            foreach (var hit in hitsRoot.GetProperty("hits").EnumerateArray())
            {
                var source = hit.GetProperty("_source");
                var doc = source.Deserialize<ProductSearchDocument>(ElasticJson.Options);
                if (doc is not null)
                    items.Add(ToModel(doc));
            }
        }

        var facets = root.TryGetProperty("aggregations", out var aggs)
            ? ParseFacets(aggs)
            : new ProductFacets();

        return new ProductSearchResult
        {
            Items = new PagedList<ProductSearchModel>(items, total),
            Facets = facets
        };
    }

    private static ProductFacets ParseFacets(JsonElement aggs) => new()
    {
        Categories = ParseBuckets(aggs, "categories"),
        Difficulty = ParseBuckets(aggs, "difficulty"),
        LightNeed = ParseBuckets(aggs, "lightNeed"),
        Watering = ParseBuckets(aggs, "watering"),
        PriceRange = ParsePriceRange(aggs),
        PetSafeCount = ParseFilterCount(aggs, "petSafe"),
        InStockCount = ParseFilterCount(aggs, "inStock"),
        Attributes = ParseAttributeFacets(aggs)
    };

    private static Dictionary<string, IReadOnlyList<FacetBucket>> ParseAttributeFacets(JsonElement aggs)
    {
        var result = new Dictionary<string, IReadOnlyList<FacetBucket>>();

        if (!aggs.TryGetProperty("attributes", out var attrAgg) ||
            !attrAgg.TryGetProperty("by_slug", out var bySlug) ||
            !bySlug.TryGetProperty("buckets", out var slugBuckets))
            return result;

        foreach (var slugBucket in slugBuckets.EnumerateArray())
        {
            var slug = slugBucket.GetProperty("key").ToString();
            var values = new List<FacetBucket>();

            if (slugBucket.TryGetProperty("by_value", out var byValue) &&
                byValue.TryGetProperty("buckets", out var valueBuckets))
            {
                foreach (var valueBucket in valueBuckets.EnumerateArray())
                {
                    values.Add(new FacetBucket(
                        valueBucket.GetProperty("key").ToString(),
                        valueBucket.GetProperty("doc_count").GetInt64()));
                }
            }

            result[slug] = values;
        }

        return result;
    }

    private static List<FacetBucket> ParseBuckets(JsonElement aggs, string name)
    {
        var result = new List<FacetBucket>();
        if (!aggs.TryGetProperty(name, out var agg) ||
            !agg.TryGetProperty("buckets", out var buckets))
            return result;

        foreach (var bucket in buckets.EnumerateArray())
        {
            var key = bucket.GetProperty("key").ToString();
            var count = bucket.GetProperty("doc_count").GetInt64();
            result.Add(new FacetBucket(key, count));
        }

        return result;
    }

    private static PriceRangeFacet? ParsePriceRange(JsonElement aggs)
    {
        if (!aggs.TryGetProperty("priceStats", out var stats))
            return null;

        if (stats.GetProperty("count").GetInt64() == 0)
            return null;

        var min = stats.GetProperty("min").GetDecimal();
        var max = stats.GetProperty("max").GetDecimal();
        return new PriceRangeFacet(min, max);
    }

    private static long ParseFilterCount(JsonElement aggs, string name)
        => aggs.TryGetProperty(name, out var agg) && agg.TryGetProperty("doc_count", out var count)
            ? count.GetInt64()
            : 0;

    private static ProductSearchModel ToModel(ProductSearchDocument d) => new()
    {
        Id = d.Id,
        Slug = d.Slug,
        Name = d.Name,
        ThumbnailUrl = d.ThumbnailUrl,
        StoreId = d.StoreId,
        StoreName = d.StoreName,
        StoreSlug = d.StoreSlug,
        CategoryId = d.CategoryId,
        CategoryName = d.CategoryName,
        DefaultVariantId = d.DefaultVariantId,
        Price = d.Price,
        CompareAtPrice = d.CompareAtPrice,
        HasDiscount = d.HasDiscount,
        DiscountPercent = d.DiscountPercent,
        MinPrice = d.MinPrice,
        AverageRating = d.AverageRating,
        ReviewCount = d.ReviewCount,
        InStock = d.InStock,
        IsFeatured = d.IsFeatured,
        PetSafe = d.PetSafe,
        Difficulty = d.Difficulty
    };

    // ─────────────────────────── DSL yordamchilari ───────────────────────────

    private static void AddTermIf(List<object> filters, string field, Guid? value)
    {
        if (value is { } id)
            filters.Add(Term(field, id));
    }

    private static void AddTermIf(List<object> filters, string field, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
            filters.Add(Term(field, value));
    }

    private static Dictionary<string, object> Term(string field, object value) => new()
    {
        ["term"] = new Dictionary<string, object> { [field] = value }
    };

    private static Dictionary<string, object> NestedAttributeFilter(
        string slug,
        IReadOnlyList<string> values) => new()
    {
        ["nested"] = new Dictionary<string, object>
        {
            ["path"] = "attributes",
            ["query"] = new Dictionary<string, object>
            {
                ["bool"] = new Dictionary<string, object>
                {
                    ["filter"] = new List<object>
                    {
                        Term("attributes.slug", slug),
                        new Dictionary<string, object>
                        {
                            ["terms"] = new Dictionary<string, object> { ["attributes.value"] = values }
                        }
                    }
                }
            }
        }
    };

    private static Dictionary<string, object> Range(string field, object? gte = null, object? lte = null)
    {
        var bounds = new Dictionary<string, object>();
        if (gte is not null) bounds["gte"] = gte;
        if (lte is not null) bounds["lte"] = lte;
        return new Dictionary<string, object> { ["range"] = new Dictionary<string, object> { [field] = bounds } };
    }

    private static Dictionary<string, object> SortBy(string field, string order) => new()
    {
        [field] = new Dictionary<string, object> { ["order"] = order }
    };

    private static Dictionary<string, object> Terms(string field, int size) => new()
    {
        ["terms"] = new Dictionary<string, object> { ["field"] = field, ["size"] = size }
    };
}
