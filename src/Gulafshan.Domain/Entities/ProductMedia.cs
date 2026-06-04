using Gulafshan.Domain.Entities.Commons;
using Gulafshan.Domain.Enums;

namespace Gulafshan.Domain.Entities
{
    public sealed class ProductMedia : Entity
    {
        private ProductMedia() { }

        public Guid ProductId { get; private set; }
        public Product Product { get; private set; } = null!;

        // Image or video
        public MediaType Type { get; private set; }

        // Object storage dagi yo'llar
        public string OriginalUrl { get; private set; } = string.Empty;
        public string? MediumUrl { get; private set; }
        public string? ThumbnailUrl { get; private set; }

        // Meta
        public string? AltText { get; private set; }
        public long FileSizeBytes { get; private set; }
        public int? Width { get; private set; }
        public int? Height { get; private set; }
        public int? DurationSeconds { get; private set; }

        // Tartib
        public int SortOrder { get; private set; }
        public bool IsPrimary { get; private set; }

        // Rasm uchun factory
        public static ProductMedia CreateImage(
            Guid productId,
            string originalUrl,
            string mediumUrl,
            string thumbnailUrl,
            long fileSize,
            int width,
            int height,
            int sortOrder,
            string? altText = null)
        {
            return new ProductMedia
            {
                Id = Guid.NewGuid(),
                ProductId = productId,
                Type = MediaType.Image,
                OriginalUrl = originalUrl,
                MediumUrl = mediumUrl,
                ThumbnailUrl = thumbnailUrl,
                FileSizeBytes = fileSize,
                Width = width,
                Height = height,
                SortOrder = sortOrder,
                AltText = altText,
                IsPrimary = sortOrder == 0
            };
        }

        // Video uchun factory
        public static ProductMedia CreateVideo(
            Guid productId,
            string originalUrl,
            string thumbnailUrl,
            long fileSize,
            int durationSeconds,
            int sortOrder)
        {
            return new ProductMedia
            {
                Id = Guid.NewGuid(),
                ProductId = productId,
                Type = MediaType.Video,
                OriginalUrl = originalUrl,
                ThumbnailUrl = thumbnailUrl,
                FileSizeBytes = fileSize,
                DurationSeconds = durationSeconds,
                SortOrder = sortOrder,
                IsPrimary = false
            };
        }

        public void SetAsPrimary() => IsPrimary = true;
        public void RemovePrimary() => IsPrimary = false;
        public void UpdateSortOrder(int order) => SortOrder = order;
    }

}
