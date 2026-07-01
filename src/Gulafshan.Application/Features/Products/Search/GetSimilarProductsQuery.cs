using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Products.Search;

/// <summary>Berilgan mahsulotga o'xshash mahsulotlar (ES more_like_this). Public.</summary>
public sealed record GetSimilarProductsQuery(Guid ProductId, int Size)
    : IRequest<ErrorOr<IReadOnlyList<ProductSearchModel>>>;
