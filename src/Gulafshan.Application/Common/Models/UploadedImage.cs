namespace Gulafshan.Application.Common.Models;

public sealed record UploadedImage(
    string OriginalPath,
    string MediumPath,
    string ThumbnailPath,
    int Width,
    int Height,
    long FileSizeBytes);
