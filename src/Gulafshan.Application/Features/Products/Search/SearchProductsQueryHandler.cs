using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using MediatR;

namespace Gulafshan.Application.Features.Products.Search;

internal sealed class SearchProductsQueryHandler(IProductSearchService searchService)
    : IRequestHandler<SearchProductsQuery, ErrorOr<ProductSearchResult>>
{
    public async Task<ErrorOr<ProductSearchResult>> Handle(
        SearchProductsQuery request,
        CancellationToken cancellationToken)
    {
        var criteria = new ProductSearchCriteria
        {
            Text = request.Text,
            CategoryId = request.CategoryId,
            StoreId = request.StoreId,
            MinPrice = request.MinPrice,
            MaxPrice = request.MaxPrice,
            InStockOnly = request.InStockOnly,
            PetSafeOnly = request.PetSafeOnly,
            Difficulty = request.Difficulty,
            LightNeed = request.LightNeed,
            Watering = request.Watering,
            MinRating = request.MinRating,
            FeaturedOnly = request.FeaturedOnly,
            SoldOnly = request.SoldOnly,
            Attributes = request.Attributes,
            Ids = request.Ids,
            Sort = request.Sort,
            Page = request.Page < 1 ? 1 : request.Page,
            PageSize = request.PageSize is < 1 or > 100 ? 24 : request.PageSize
        };

        return await searchService.SearchAsync(criteria, cancellationToken);
    }
}
