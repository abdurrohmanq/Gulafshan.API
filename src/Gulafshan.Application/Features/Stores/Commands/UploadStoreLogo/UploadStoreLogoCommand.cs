using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Stores.Commands.UploadStoreLogo;

public sealed record UploadStoreLogoCommand(
    Stream FileStream,
    string FileName,
    string ContentType,
    long FileSize) : IRequest<ErrorOr<UploadStoreLogoResponse>>;

public sealed record UploadStoreLogoResponse(
    Guid LogoId,
    string OriginalUrl,
    string MediumUrl,
    string ThumbnailUrl);
