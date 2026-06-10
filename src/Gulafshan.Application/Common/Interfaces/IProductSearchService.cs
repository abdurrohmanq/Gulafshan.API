using Gulafshan.Application.Features.Products.Search;

namespace Gulafshan.Application.Common.Interfaces;

/// <summary>
/// Mahsulot qidiruvi va browse uchun read-model (Elasticsearch). Marketplace dashboard'i
/// va qidiruv shu xizmatdan o'qiydi; mahsulot detali esa Postgres'dan (source of truth).
/// </summary>
public interface IProductSearchService
{
    Task<ProductSearchResult> SearchAsync(
        ProductSearchCriteria criteria,
        CancellationToken cancellationToken);
}
