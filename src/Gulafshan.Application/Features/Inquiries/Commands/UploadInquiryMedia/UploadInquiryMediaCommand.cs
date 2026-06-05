using ErrorOr;
using Gulafshan.Domain.Enums;
using MediatR;

namespace Gulafshan.Application.Features.Inquiries.Commands.UploadInquiryMedia;

public sealed record UploadInquiryMediaCommand(
    Guid MessageId,
    Stream FileStream,
    string FileName,
    string ContentType,
    long FileSize) : IRequest<ErrorOr<UploadInquiryMediaResponse>>;

public sealed record UploadInquiryMediaResponse(
    Guid MediaId,
    string OriginalUrl,
    string? ThumbnailUrl,
    MediaType Type);
