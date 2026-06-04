using Gulafshan.Application.Common.Models;

namespace Gulafshan.Application.Common.Interfaces;

public interface IStorageService
{
    Task<UploadedImage> UploadImageAsync(
        Stream stream,
        string fileName,
        string folder,
        CancellationToken cancellationToken = default);

    Task<UploadedFile> UploadVideoAsync(
        Stream stream,
        string fileName,
        string folder,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(string filePath, CancellationToken cancellationToken = default);

    Task DeleteManyAsync(IEnumerable<string> filePaths, CancellationToken cancellationToken = default);

    string GetPublicUrl(string filePath);
}
