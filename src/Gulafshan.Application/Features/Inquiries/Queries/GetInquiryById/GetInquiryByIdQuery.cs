using ErrorOr;
using Gulafshan.Application.Features.Inquiries.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.Inquiries.Queries.GetInquiryById;

public sealed record GetInquiryByIdQuery(Guid InquiryId)
    : IRequest<ErrorOr<InquiryDetailsModel>>;
