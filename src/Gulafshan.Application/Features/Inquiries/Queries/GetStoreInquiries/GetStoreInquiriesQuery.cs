using ErrorOr;
using Gulafshan.Application.Features.Inquiries.Queries.Models;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.Application.Features.Inquiries.Queries.GetStoreInquiries;

/// <summary>Sotuvchi do'koniga kelgan savol-javob suhbatlari (paged).</summary>
public sealed record GetStoreInquiriesQuery
    : FilteringRequest, IRequest<ErrorOr<PagedList<InquirySummaryModel>>>;
