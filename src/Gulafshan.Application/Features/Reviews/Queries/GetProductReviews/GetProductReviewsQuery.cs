using ErrorOr;
using Gulafshan.Application.Features.Reviews.Queries.Models;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.Application.Features.Reviews.Queries.GetProductReviews;

/// <summary>Mahsulotning tasdiqlangan sharhlari (public, paged).</summary>
public sealed record GetProductReviewsQuery
    : FilteringRequest, IRequest<ErrorOr<PagedList<ReviewModel>>>
{
    public Guid ProductId { get; init; }
}
