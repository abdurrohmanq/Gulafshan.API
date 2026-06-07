using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Inquiries.Commands.UploadInquiryMedia;

public sealed record UploadInquiryMediaCommand(
    Guid MessageId,
    Stream FileStream,
    string FileName,
    string ContentType,
    long FileSize) : IRequest<ErrorOr<Guid>>;
