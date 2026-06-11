using ErrorOr;
using Gulafshan.Application.Features.Inquiries.Queries.Models;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.Application.Features.Inquiries.Queries.GetMyInquiries;

/// <summary>Joriy mijozning savol-javob suhbatlari (paged).</summary>
public sealed record GetMyInquiriesQuery
    : FilteringRequest, IRequest<ErrorOr<PagedList<InquirySummaryModel>>>;
