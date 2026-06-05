using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Inquiries.Commands.DeleteInquiryMedia;

public sealed record DeleteInquiryMediaCommand(Guid MessageId, Guid MediaId) : IRequest<ErrorOr<Deleted>>;
