using Gulafshan.Paging;

namespace Gulafshan.Application.Features.Products.Search;

/// <summary>
/// Qidiruv natijasi: sahifalangan kartochkalar + facetlar.
/// Oddiy list query'lardan farqli — ES aggregation natijalari ham qaytariladi.
/// </summary>
public sealed record ProductSearchResult
{
    public required PagedList<ProductSearchModel> Items { get; init; }
    public required ProductFacets Facets { get; init; }
}
