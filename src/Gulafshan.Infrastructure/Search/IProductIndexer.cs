namespace Gulafshan.Infrastructure.Search;

/// <summary>
/// Mahsulotni Elasticsearch indexiga yozadi/o'chiradi. Faqat Infrastructure ichida
/// (outbox processor) ishlatiladi — DB'dan to'liq hujjatni qurib indexlaydi.
/// </summary>
internal interface IProductIndexer
{
    Task IndexAsync(Guid productId, CancellationToken cancellationToken);
    Task RemoveAsync(Guid productId, CancellationToken cancellationToken);
}
