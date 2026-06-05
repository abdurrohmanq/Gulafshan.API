namespace Gulafshan.Application.Common.Constants;

public static class MediaLimits
{
    public const long MaxImageSizeBytes = 10 * 1024 * 1024;
    public const long MaxVideoSizeBytes = 50 * 1024 * 1024;
    public const int MaxImagesPerProduct = 10;
    public const int MaxVideosPerProduct = 2;
    public const int MaxImagesPerReview = 5;
    public const int MaxVideosPerReview = 1;
    public const int MaxImagesPerMessage = 5;
    public const int MaxVideosPerMessage = 1;

    public static readonly string[] AllowedImageContentTypes =
        ["image/jpeg", "image/png", "image/webp"];

    public static readonly string[] AllowedVideoContentTypes =
        ["video/mp4", "video/webm"];

    public static bool IsImage(string contentType) =>
        AllowedImageContentTypes.Contains(contentType);

    public static bool IsVideo(string contentType) =>
        AllowedVideoContentTypes.Contains(contentType);

    public static bool IsSupported(string contentType) =>
        IsImage(contentType) || IsVideo(contentType);
}
