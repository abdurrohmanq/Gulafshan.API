using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Stores.Commands.UploadStoreLogo;

public sealed record UploadStoreLogoCommand(
    Stream FileStream,
    string FileName,
    string ContentType,
    long FileSize) : IRequest<ErrorOr<Guid>>;
