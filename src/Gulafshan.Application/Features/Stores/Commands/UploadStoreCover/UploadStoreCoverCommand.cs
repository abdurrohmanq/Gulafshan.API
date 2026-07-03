using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Stores.Commands.UploadStoreCover;

/// <summary>Do'kon sahifasi orqa fon (cover) rasmini yuklaydi. Sotuvchi o'z do'koniga.</summary>
public sealed record UploadStoreCoverCommand(
    Stream FileStream,
    string FileName,
    string ContentType,
    long FileSize) : IRequest<ErrorOr<Updated>>;
