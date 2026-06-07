using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Reviews.Commands.UploadReviewMedia;

public sealed record UploadReviewMediaCommand(
    Guid ReviewId,
    Stream FileStream,
    string FileName,
    string ContentType,
    long FileSize) : IRequest<ErrorOr<Guid>>;
