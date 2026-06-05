using Gulafshan.Domain.Entities.Commons;
using Gulafshan.Domain.Enums;

namespace Gulafshan.Domain.Entities;

public sealed class ReviewMedia : Entity
{
    private ReviewMedia() { }

    public Guid ReviewId { get; private set; }
    public Review Review { get; private set; } = null!;

    public MediaType Type { get; private set; }

    public string OriginalUrl { get; private set; } = string.Empty;
    public string? MediumUrl { get; private set; }
    public string? ThumbnailUrl { get; private set; }

    public string? AltText { get; private set; }
    public long FileSizeBytes { get; private set; }
    public int? Width { get; private set; }
    public int? Height { get; private set; }
    public int? DurationSeconds { get; private set; }
    public int SortOrder { get; private set; }

    public static ReviewMedia CreateImage(
        Guid reviewId,
        string originalUrl,
        string mediumUrl,
        string thumbnailUrl,
        long fileSizeBytes,
        int width,
        int height,
        int sortOrder,
        string? altText = null)
    {
        return new ReviewMedia
        {
            Id = Guid.NewGuid(),
            ReviewId = reviewId,
            Type = MediaType.Image,
            OriginalUrl = originalUrl,
            MediumUrl = mediumUrl,
            ThumbnailUrl = thumbnailUrl,
            FileSizeBytes = fileSizeBytes,
            Width = width,
            Height = height,
            SortOrder = sortOrder,
            AltText = altText
        };
    }

    public static ReviewMedia CreateVideo(
        Guid reviewId,
        string originalUrl,
        string thumbnailUrl,
        long fileSizeBytes,
        int durationSeconds,
        int sortOrder)
    {
        return new ReviewMedia
        {
            Id = Guid.NewGuid(),
            ReviewId = reviewId,
            Type = MediaType.Video,
            OriginalUrl = originalUrl,
            ThumbnailUrl = thumbnailUrl,
            FileSizeBytes = fileSizeBytes,
            DurationSeconds = durationSeconds,
            SortOrder = sortOrder
        };
    }
}
