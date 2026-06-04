using ErrorOr;
using Gulafshan.Domain.Enums;
using MediatR;

namespace Gulafshan.Application.Features.Products.Commands.UploadProductMedia;

public sealed record UploadProductMediaCommand(
    Guid ProductId,
    Stream FileStream,
    string FileName,
    string ContentType,
    long FileSize) : IRequest<ErrorOr<UploadProductMediaResponse>>;

public sealed record UploadProductMediaResponse(
    Guid MediaId,
    string OriginalUrl,
    string? ThumbnailUrl,
    MediaType Type);
