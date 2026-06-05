using Gulafshan.Domain.Entities.Commons;
using Gulafshan.Domain.Enums;

namespace Gulafshan.Domain.Entities;

public sealed class InquiryMedia : Entity
{
    private InquiryMedia() { }

    public Guid MessageId { get; private set; }
    public InquiryMessage Message { get; private set; } = null!;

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

    public static InquiryMedia CreateImage(
        Guid messageId,
        string originalUrl,
        string mediumUrl,
        string thumbnailUrl,
        long fileSizeBytes,
        int width,
        int height,
        int sortOrder,
        string? altText = null)
    {
        return new InquiryMedia
        {
            Id = Guid.NewGuid(),
            MessageId = messageId,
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

    public static InquiryMedia CreateVideo(
        Guid messageId,
        string originalUrl,
        string thumbnailUrl,
        long fileSizeBytes,
        int durationSeconds,
        int sortOrder)
    {
        return new InquiryMedia
        {
            Id = Guid.NewGuid(),
            MessageId = messageId,
            Type = MediaType.Video,
            OriginalUrl = originalUrl,
            ThumbnailUrl = thumbnailUrl,
            FileSizeBytes = fileSizeBytes,
            DurationSeconds = durationSeconds,
            SortOrder = sortOrder
        };
    }
}
