using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Banners.Commands.UploadBannerImage;

/// <summary>Banner rasmini yuklash (multipart). Rasm storage'ga saqlanadi, path banner'ga yoziladi.</summary>
public sealed record UploadBannerImageCommand(
    Guid BannerId,
    Stream FileStream,
    string FileName,
    string ContentType,
    long Length) : IRequest<ErrorOr<Success>>;
