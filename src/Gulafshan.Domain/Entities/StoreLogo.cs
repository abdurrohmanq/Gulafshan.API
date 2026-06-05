using Gulafshan.Domain.Entities.Commons;

namespace Gulafshan.Domain.Entities;

public sealed class StoreLogo : Entity
{
    private StoreLogo() { }

    public Guid StoreId { get; private set; }
    public Store Store { get; private set; } = null!;

    public string OriginalUrl { get; private set; } = string.Empty;
    public string MediumUrl { get; private set; } = string.Empty;
    public string ThumbnailUrl { get; private set; } = string.Empty;

    public string? AltText { get; private set; }
    public long FileSizeBytes { get; private set; }
    public int Width { get; private set; }
    public int Height { get; private set; }

    public static StoreLogo Create(
        Guid storeId,
        string originalUrl,
        string mediumUrl,
        string thumbnailUrl,
        long fileSizeBytes,
        int width,
        int height,
        string? altText = null)
    {
        return new StoreLogo
        {
            Id = Guid.NewGuid(),
            StoreId = storeId,
            OriginalUrl = originalUrl,
            MediumUrl = mediumUrl,
            ThumbnailUrl = thumbnailUrl,
            FileSizeBytes = fileSizeBytes,
            Width = width,
            Height = height,
            AltText = altText
        };
    }

    public void UpdateAltText(string? altText) => AltText = altText;
}
