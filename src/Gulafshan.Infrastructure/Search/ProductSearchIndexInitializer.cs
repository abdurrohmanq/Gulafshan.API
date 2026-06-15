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
        var alias = settings.Value.ProductsAlias;

        // Avval template — indexer index yo'qligida hujjat yozsa, ES uni avtomatik
        // yaratadi; template bo'lmasa dynamic (text) mapping qo'llanib aggregation buziladi.
        await EnsureTemplateAsync(client, index, alias, cancellationToken);

        var head = await client.GetAsync($"/{index}", cancellationToken);
        if (head.StatusCode == HttpStatusCode.OK)
        {
            logger.LogInformation("Elasticsearch index '{Index}' already exists", index);
            return;
        }

        var body = ProductSearchIndexDefinition.Build(alias);
        var response = await client.PutAsync(
            $"/{index}",
            JsonContent.Create(body, options: ElasticJson.Options),
            cancellationToken);

        response.EnsureSuccessStatusCode();
        logger.LogInformation("Created Elasticsearch index '{Index}' with alias '{Alias}'", index, alias);
    }

    private async Task EnsureTemplateAsync(
        HttpClient client, string index, string alias, CancellationToken cancellationToken)
    {
        var body = ProductSearchIndexDefinition.BuildTemplate(index, alias);
        var response = await client.PutAsync(
            $"/_index_template/{index}_template",
            JsonContent.Create(body, options: ElasticJson.Options),
            cancellationToken);

        response.EnsureSuccessStatusCode();
        logger.LogInformation("Ensured Elasticsearch index template for '{Index}'", index);
    }
}
