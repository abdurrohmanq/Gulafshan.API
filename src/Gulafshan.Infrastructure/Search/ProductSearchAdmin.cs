using System.Net;
using System.Net.Http.Json;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Gulafshan.Infrastructure.Search;

/// <summary>
/// Indexni to'g'ri mapping bilan qayta yaratadi (o'chirib → yaratadi) va barcha
/// o'chirilmagan mahsulotlarni qayta indexlaydi. Mapping o'zgarganda ishlatiladi
/// (ES'da maydon turini joyida o'zgartirib bo'lmaydi — qayta yaratish shart).
/// </summary>
internal sealed class ProductSearchAdmin(
    IHttpClientFactory httpClientFactory,
    IOptions<ElasticsearchSettings> settings,
    IApplicationDbContext db,
    IProductIndexer indexer) : IProductSearchAdmin
{
    public async Task ReindexAllAsync(CancellationToken cancellationToken)
    {
        var client = httpClientFactory.CreateClient(ElasticConstants.HttpClientName);
        var index = settings.Value.ProductsIndex;

        // 1) Eski indexni o'chiramiz (yo'q bo'lsa — muammo emas).
        var delete = await client.DeleteAsync($"/{index}", cancellationToken);
        if (delete.StatusCode != HttpStatusCode.NotFound)
            delete.EnsureSuccessStatusCode();

        // 2) To'g'ri mapping bilan qayta yaratamiz.
        var body = ProductSearchIndexDefinition.Build(settings.Value.ProductsAlias);
        var create = await client.PutAsync(
            $"/{index}",
            JsonContent.Create(body, options: ElasticJson.Options),
            cancellationToken);
        create.EnsureSuccessStatusCode();

        // 3) Barcha o'chirilmagan mahsulotlarni qayta indexlaymiz (global filter soft-delete'ni chiqaradi).
        var productIds = await db.Products
            .AsNoTracking()
            .Select(p => p.Id)
            .ToListAsync(cancellationToken);

        foreach (var productId in productIds)
            await indexer.IndexAsync(productId, cancellationToken);
    }
}
