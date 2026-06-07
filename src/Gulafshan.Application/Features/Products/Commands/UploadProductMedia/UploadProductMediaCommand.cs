using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Products.Commands.UploadProductMedia;

public sealed record UploadProductMediaCommand(
    Guid ProductId,
    Stream FileStream,
    string FileName,
    string ContentType,
    long FileSize) : IRequest<ErrorOr<Guid>>;
