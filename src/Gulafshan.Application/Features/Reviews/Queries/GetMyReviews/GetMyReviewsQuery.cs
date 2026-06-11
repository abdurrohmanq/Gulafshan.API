using ErrorOr;
using Gulafshan.Application.Features.Reviews.Queries.Models;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.Application.Features.Reviews.Queries.GetMyReviews;

/// <summary>Joriy mijozning o'z sharhlari (har qanday status, paged).</summary>
public sealed record GetMyReviewsQuery
    : FilteringRequest, IRequest<ErrorOr<PagedList<ReviewModel>>>;
