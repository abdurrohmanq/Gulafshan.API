using ErrorOr;
using Gulafshan.Domain.Enums;
using MediatR;

namespace Gulafshan.Application.Features.Reviews.Commands.UploadReviewMedia;

public sealed record UploadReviewMediaCommand(
    Guid ReviewId,
    Stream FileStream,
    string FileName,
    string ContentType,
    long FileSize) : IRequest<ErrorOr<UploadReviewMediaResponse>>;

public sealed record UploadReviewMediaResponse(
    Guid MediaId,
    string OriginalUrl,
    string? ThumbnailUrl,
    MediaType Type);
