using System.Net;
using System.Net.Http.Json;
using Gulafshan.Infrastructure.Settings;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Gulafshan.Infrastructure.Search;

/// <summary>
/// Ishga tushganda Elasticsearch'da mahsulot indexini (mapping + analyzer + alias bilan)
/// yaratadi. Idempotent — index allaqachon bo'lsa hech narsa qilmaydi. ES o'chiq bo'lsa
/// exponential backoff bilan tayyor bo'lguncha kutadi.
/// </summary>
internal sealed class ProductSearchIndexInitializer(
    IHttpClientFactory httpClientFactory,
    IOptions<ElasticsearchSettings> settings,
    ILogger<ProductSearchIndexInitializer> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var attempt = 0;

        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                await EnsureIndexAsync(cancellationToken);
                return;
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (Exception ex)
            {
                attempt++;
                var delaySecs = Math.Min(Math.Pow(2, attempt), 30);
                logger.LogWarning(
                    ex,
                    "Elasticsearch unavailable (attempt {Attempt}). Retrying in {Delay}s...",
                    attempt, delaySecs);

                await Task.Delay(TimeSpan.FromSeconds(delaySecs), cancellationToken);
            }
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private async Task EnsureIndexAsync(CancellationToken cancellationToken)
    {
        var client = httpClientFactory.CreateClient(ElasticConstants.HttpClientName);
        var index = settings.Value.ProductsIndex;

        var head = await client.GetAsync($"/{index}", cancellationToken);
        if (head.StatusCode == HttpStatusCode.OK)
        {
            logger.LogInformation("Elasticsearch index '{Index}' already exists", index);
            return;
        }

        var body = BuildIndexDefinition(settings.Value.ProductsAlias);
        var response = await client.PutAsync(
            $"/{index}",
            JsonContent.Create(body, options: ElasticJson.Options),
            cancellationToken);

        response.EnsureSuccessStatusCode();
        logger.LogInformation("Created Elasticsearch index '{Index}' with alias '{Alias}'",
            index, settings.Value.ProductsAlias);
    }

    private static object BuildIndexDefinition(string alias) => new
    {
        aliases = new Dictionary<string, object> { [alias] = new { } },
        settings = new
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
        },
        mappings = new
        {
            properties = new Dictionary<string, object>
            {
                ["id"] = Keyword(),
                ["slug"] = Keyword(),
                ["name"] = TextWithKeyword(),
                ["description"] = Text(),
                ["thumbnailUrl"] = new { type = "keyword", index = false },
                ["storeId"] = Keyword(),
                ["storeName"] = TextWithKeyword(),
                ["storeSlug"] = Keyword(),
                ["categoryId"] = Keyword(),
                ["categoryIds"] = Keyword(),
                ["categoryName"] = TextWithKeyword(),
                ["categoryNameRu"] = Text(),
                ["price"] = Type("double"),
                ["compareAtPrice"] = Type("double"),
                ["hasDiscount"] = Type("boolean"),
                ["discountPercent"] = Type("integer"),
                ["minPrice"] = Type("double"),
                ["maxPrice"] = Type("double"),
                ["averageRating"] = Type("float"),
                ["reviewCount"] = Type("integer"),
                ["viewCount"] = Type("integer"),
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
