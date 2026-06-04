namespace Gulafshan.Application.Common.Models;

public sealed record UploadedFile(
    string FilePath,
    long FileSizeBytes);
