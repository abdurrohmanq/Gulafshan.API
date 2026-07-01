using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using MediatR;

namespace Gulafshan.Application.Features.Products.Search;

internal sealed class GetSimilarProductsQueryHandler(IProductSearchService searchService)
    : IRequestHandler<GetSimilarProductsQuery, ErrorOr<IReadOnlyList<ProductSearchModel>>>
{
    public async Task<ErrorOr<IReadOnlyList<ProductSearchModel>>> Handle(
        GetSimilarProductsQuery request,
        CancellationToken cancellationToken)
    {
        var size = request.Size is < 1 or > 24 ? 6 : request.Size;
        var result = await searchService.SearchSimilarAsync(request.ProductId, size, cancellationToken);

        return result.Items.Data;
    }
}
