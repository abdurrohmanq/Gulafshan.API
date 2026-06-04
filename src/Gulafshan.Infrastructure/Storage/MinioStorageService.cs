using Gulafshan.Application.Common.Constants;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Common.Models;
using Gulafshan.Infrastructure.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Minio;
using Minio.DataModel.Args;
using SkiaSharp;

namespace Gulafshan.Infrastructure.Storage;

internal sealed class MinioStorageService(
    IMinioClient minio,
    IOptions<StorageSettings> settings,
    ILogger<MinioStorageService> logger)
    : IStorageService
{
    private readonly StorageSettings _settings = settings.Value;

    public async Task<UploadedImage> UploadImageAsync(
        Stream stream,
        string fileName,
        string folder,
        CancellationToken cancellationToken = default)
    {
        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms, cancellationToken);
        var imageBytes = ms.ToArray();

        using var original = SKBitmap.Decode(imageBytes)
            ?? throw new InvalidOperationException("Rasm o'qib bo'lmadi.");

        var id = Guid.NewGuid().ToString("N")[..12];

        var originalPath = $"{folder}/{id}/original.webp";
        var mediumPath   = $"{folder}/{id}/medium.webp";
        var thumbPath    = $"{folder}/{id}/thumb.webp";

        using var resizedOriginal = ResizeMax(original, ImageSizes.OriginalMaxWidth, ImageSizes.OriginalMaxHeight);
        using var resizedMedium   = ResizeMax(original, ImageSizes.MediumWidth,      ImageSizes.MediumHeight);
        using var resizedThumb    = ResizeCrop(original, ImageSizes.ThumbWidth,      ImageSizes.ThumbHeight);

        long fileSize;

        using (var buf = EncodeWebP(resizedOriginal))
        {
            fileSize = buf.Size;
            await UploadDataAsync(originalPath, buf, cancellationToken);
        }

        using (var buf = EncodeWebP(resizedMedium))
            await UploadDataAsync(mediumPath, buf, cancellationToken);

        using (var buf = EncodeWebP(resizedThumb))
            await UploadDataAsync(thumbPath, buf, cancellationToken);

        logger.LogInformation("Uploaded image {Id} to {Folder}", id, folder);

        return new UploadedImage(
            originalPath, mediumPath, thumbPath,
            resizedOriginal.Width, resizedOriginal.Height,
            fileSize);
    }

    public async Task<UploadedFile> UploadVideoAsync(
        Stream stream,
        string fileName,
        string folder,
        CancellationToken cancellationToken = default)
    {
        var id = Guid.NewGuid().ToString("N")[..12];
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        var objectPath = $"{folder}/{id}/video{ext}";

        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms, cancellationToken);
        ms.Position = 0;

        await UploadStreamAsync(objectPath, ms, "video/mp4", cancellationToken);

        logger.LogInformation("Uploaded video {Id} to {Folder}", id, folder);

        return new UploadedFile(objectPath, ms.Length);
    }

    public async Task DeleteAsync(string filePath, CancellationToken cancellationToken = default)
    {
        await minio.RemoveObjectAsync(
            new RemoveObjectArgs()
                .WithBucket(_settings.BucketName)
                .WithObject(filePath),
            cancellationToken);
    }

    public Task DeleteManyAsync(IEnumerable<string> filePaths, CancellationToken cancellationToken = default)
        => Task.WhenAll(filePaths.Select(p => DeleteAsync(p, cancellationToken)));

    public string GetPublicUrl(string filePath)
        => $"{_settings.PublicEndpoint.TrimEnd('/')}/{_settings.BucketName}/{filePath}";

    // ── Yordamchi metodlar ──────────────────────────────────────────────────

    private static SKBitmap ResizeMax(SKBitmap src, int maxW, int maxH)
    {
        if (src.Width <= maxW && src.Height <= maxH)
            return src.Copy();

        var scale = Math.Min((float)maxW / src.Width, (float)maxH / src.Height);
        var info = new SKImageInfo((int)(src.Width * scale), (int)(src.Height * scale));
        return src.Resize(info, SKSamplingOptions.Default)!;
    }

    private static SKBitmap ResizeCrop(SKBitmap src, int targetW, int targetH)
    {
        var scale = Math.Max((float)targetW / src.Width, (float)targetH / src.Height);
        var scaledW = (int)(src.Width * scale);
        var scaledH = (int)(src.Height * scale);

        using var scaled = src.Resize(new SKImageInfo(scaledW, scaledH), SKSamplingOptions.Default)!;

        var x = (scaledW - targetW) / 2;
        var y = (scaledH - targetH) / 2;

        var dest = new SKBitmap(targetW, targetH);
        scaled.ExtractSubset(dest, SKRectI.Create(x, y, targetW, targetH));
        return dest;
    }

    private static SKData EncodeWebP(SKBitmap bitmap)
    {
        using var image = SKImage.FromBitmap(bitmap);
        return image.Encode(SKEncodedImageFormat.Webp, ImageSizes.WebPQuality);
    }

    private async Task UploadDataAsync(
        string objectPath,
        SKData data,
        CancellationToken cancellationToken)
    {
        using var dataStream = data.AsStream();
        using var ms = new MemoryStream();
        await dataStream.CopyToAsync(ms, cancellationToken);
        ms.Position = 0;
        await UploadStreamAsync(objectPath, ms, "image/webp", cancellationToken);
    }

    private async Task UploadStreamAsync(
        string objectPath,
        MemoryStream ms,
        string contentType,
        CancellationToken cancellationToken)
    {
        await minio.PutObjectAsync(
            new PutObjectArgs()
                .WithBucket(_settings.BucketName)
                .WithObject(objectPath)
                .WithStreamData(ms)
                .WithObjectSize(ms.Length)
                .WithContentType(contentType),
            cancellationToken);
    }
}
