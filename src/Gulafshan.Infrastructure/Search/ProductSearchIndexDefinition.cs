namespace Gulafshan.Infrastructure.Search;

/// <summary>
/// Mahsulot indexining mapping + analyzer + alias ta'rifi. Initializer (yaratish),
/// admin reindex (qayta yaratish) va index template (avtomatik yaratishni himoyalash)
/// shu yagona ta'rifdan foydalanadi — mapping har doim bir xil.
/// </summary>
internal static class ProductSearchIndexDefinition
{
    /// <summary>Indexni aniq yaratish uchun (settings + mappings + alias).</summary>
    public static object Build(string alias) => new
    {
        aliases = Aliases(alias),
        settings = Settings(),
        mappings = Mappings()
    };

    /// <summary>
    /// Composable index template. Indexer hujjat yozganda index hali yo'q bo'lsa,
    /// Elasticsearch uni avtomatik yaratadi — template bo'lmasa dynamic (hammasi `text`)
    /// mapping qo'llaniladi va aggregation/sort buziladi. Template shu poygani yopadi:
    /// avtomatik yaratilgan index ham to'g'ri mapping + alias oladi.
    /// </summary>
    public static object BuildTemplate(string indexPattern, string alias) => new
    {
        index_patterns = new[] { indexPattern },
        template = new
        {
            aliases = Aliases(alias),
            settings = Settings(),
            mappings = Mappings()
        }
    };

    private static Dictionary<string, object> Aliases(string alias) => new() { [alias] = new { } };

    private static object Settings() => new
    {
        number_of_shards = 1,
        number_of_replicas = 0,
        analysis = new
        {
            analyzer = new
            {
                gulafshan_folded = new
                {
                    type = "custom",
                    tokenizer = "standard",
                    filter = new[] { "lowercase", "asciifolding" }
                }
            }
        }
    };

    private static object Mappings() => new
    {
        properties = new Dictionary<string, object>
        {
            ["id"] = Keyword(),
            ["slug"] = Keyword(),
            ["name"] = TextWithKeyword(),
            ["description"] = Text(),
            ["defaultVariantId"] = Keyword(),
            ["thumbnailUrl"] = new { type = "keyword", index = false },
            ["storeId"] = Keyword(),
            ["storeName"] = TextWithKeyword(),
            ["storeSlug"] = Keyword(),
            ["categoryId"] = Keyword(),
            ["categoryIds"] = Keyword(),
            ["categoryName"] = TextWithKeyword(),
            ["categoryNameRu"] = Text(),
            ["categoryNames"] = Text(),
            ["price"] = Type("double"),
            ["compareAtPrice"] = Type("double"),
            ["hasDiscount"] = Type("boolean"),
            ["discountPercent"] = Type("integer"),
            ["minPrice"] = Type("double"),
            ["maxPrice"] = Type("double"),
            ["averageRating"] = Type("float"),
            ["reviewCount"] = Type("integer"),
            ["viewCount"] = Type("integer"),
            ["soldCount"] = Type("integer"),
            ["inStock"] = Type("boolean"),
            ["difficulty"] = Keyword(),
            ["lightNeed"] = Keyword(),
            ["watering"] = Keyword(),
            ["humidity"] = Keyword(),
            ["toxicity"] = Keyword(),
            ["petSafe"] = Type("boolean"),
            ["potSizes"] = Keyword(),
            ["heightCm"] = Type("float"),
            ["attributes"] = new
            {
                type = "nested",
                properties = new Dictionary<string, object>
                {
                    ["slug"] = new { type = "keyword" },
                    ["value"] = new { type = "keyword" }
                }
            },
            ["isFeatured"] = Type("boolean"),
            ["createdAt"] = Type("date"),
            ["updatedAt"] = Type("date")
        }
    };

    private static object Type(string type) => new { type };
    private static object Keyword() => new { type = "keyword" };
    private static object Text() => new { type = "text", analyzer = "gulafshan_folded" };
    private static object TextWithKeyword() => new
    {
        type = "text",
        analyzer = "gulafshan_folded",
        fields = new { keyword = new { type = "keyword" } }
    };
}
