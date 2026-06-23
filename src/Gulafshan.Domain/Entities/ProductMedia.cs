using Gulafshan.Domain.Entities.Commons;
using Gulafshan.Domain.Enums;

namespace Gulafshan.Domain.Entities
{
    public sealed class ProductMedia : Entity
    {
        private ProductMedia() { }

        public Guid ProductId { get; private set; }
        public Product Product { get; private set; } = null!;

        /// <summary>
        /// null = umumiy rasm (barcha variantlarga ko'rinadi).
        /// qiymat = faqat shu variantga xos rasm.
        /// </summary>
        public Guid? VariantId { get; private set; }
        public ProductVariant? Variant { get; private set; }

        /// <summary>
        /// Bu media turini ko'rsatadi.
        /// Masalan, rasm (image) yoki video (video).
        /// </summary>
        public MediaType Type { get; private set; }

        /// <summary>
        /// Bu media faylining asl URL manzili.
        /// Masalan, S3 yoki boshqa object storage xizmatidagi to'liq URL.
        /// </summary>
        public string OriginalUrl { get; private set; } = string.Empty;

        /// <summary>
        /// Bu media faylining o'rtacha o'lchamdagi versiyasining URL manzili.
        /// </summary>
        public string? MediumUrl { get; private set; }

        /// <summary>
        /// Bu media faylining kichik o'lchamdagi
        /// </summary>
        public string? ThumbnailUrl { get; private set; }

        // Meta
        /// <summary>
        /// Bu media faylining alt matni. Asosan rasm uchun ishlatiladi.
        /// </summary>
        public string? AltText { get; private set; }

        /// <summary>
        /// Bu media faylining hajmi baytlarda.
        /// Masalan, 204800 (200 KB) yoki 10485760 (10 MB).
        /// </summary>
        public long FileSizeBytes { get; private set; }

        /// <summary>
        /// Bu media faylining o'lchamlari. Asosan rasm uchun ishlatiladi.
        /// </summary>
        public int? Width { get; private set; }

        /// <summary>
        /// Bu media faylining o'lchamlari. Asosan rasm uchun ishlatiladi.
        /// </summary>
        public int? Height { get; private set; }
        /// <summary>
        /// Bu media faylining davomiyligi soniyalarda. Asosan video uchun ishlatiladi.
        /// </summary>
        public int? DurationSeconds { get; private set; }

        /// <summary>
        /// Bu media faylining mahsulot sahifasida ko'rsatilish tartibini belgilaydi.
        /// </summary>
        public int SortOrder { get; private set; }

        /// <summary>
        /// Bu media faylining asosiy (primary) ekanligini ko'rsatadi.
        /// </summary>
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

        // Variantga xos rasm factory
        public static ProductMedia CreateImageForVariant(
            Guid productId,
            Guid variantId,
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
                VariantId = variantId,
                Type = MediaType.Image,
                OriginalUrl = originalUrl,
                MediumUrl = mediumUrl,
                ThumbnailUrl = thumbnailUrl,
                FileSizeBytes = fileSize,
                Width = width,
                Height = height,
                SortOrder = sortOrder,
                AltText = altText,
                IsPrimary = false   // variant rasmi global primary bo'lolmaydi
            };
        }

        public void AssignToVariant(Guid variantId) => VariantId = variantId;
        public void DetachFromVariant() => VariantId = null;
        public void SetAsPrimary() => IsPrimary = true;
        public void RemovePrimary() => IsPrimary = false;
        public void UpdateSortOrder(int order) => SortOrder = order;
    }

}
