using ErrorOr;
using Gulafshan.Application.Features.Reviews.Queries.Models;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.Application.Features.Reviews.Queries.GetReviews;

/// <summary>Admin moderatsiyasi uchun barcha sharhlar (har qanday status, paged). Ixtiyoriy status filtri.</summary>
public sealed record GetReviewsQuery
    : FilteringRequest, IRequest<ErrorOr<PagedList<ReviewModel>>>
{
    public int? Status { get; init; }
}
