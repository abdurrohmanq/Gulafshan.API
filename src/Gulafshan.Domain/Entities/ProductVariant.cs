using Gulafshan.Domain.Entities.Commons;

namespace Gulafshan.Domain.Entities
{
    public sealed class ProductVariant : AuditableEntity
    {
        private ProductVariant() { }

        public Guid ProductId { get; private set; }
        public Product Product { get; private set; } = null!;

        // Identifikator
        /// <summary>
        /// (Stock Keeping Unit) — bu seller o'zi bergan mahsulot kodi.
        /// </summary>
        public string Sku { get; private set; } = string.Empty;

        // Narx
        /// <summary>
        /// Mahsulotning joriy narxi.
        /// </summary>
        public decimal Price { get; private set; }

        /// <summary>
        /// Chegirmadan oldingi narx.
        /// Agar bu qiymat mavjud bo'lsa va joriy narx undan past bo'lsa,
        /// mahsulot chegirmada hisoblanadi.
        /// </summary>
        public decimal? CompareAtPrice { get; private set; }

        // Stok
        /// <summary>
        /// Sellerning omborida qancha mahsulot borligini ko'rsatadi.
        /// </summary>
        public int StockQuantity { get; private set; }

        /// <summary>
        /// Buyurtma qilingan, lekin hali to'lanmagan yoki yetkazilmagan mahsulotlar soni.
        /// </summary>
        public int ReservedQuantity { get; private set; }

        // O'simlikka xos
        /// <summary>
        /// O'simlikning idish hajmi. Masalan, "9 sm" yoki "14 sm".
        /// </summary>
        public string? PotSize { get; private set; }

        /// <summary>
        /// O'simlikning balandligi santimetrda. Masalan, 30.5 (ya'ni 30.5 sm).
        /// </summary>
        public float? HeightCm { get; private set; }

        /// <summary>
        /// O'simlikning yoshini oylarda. Masalan, 6 (ya'ni 6 oy).
        /// Bu yoshga qarab o'simlikning parvarish talablari farq qilishi mumkin.
        /// </summary>
        public int? AgeMonths { get; private set; }

        // Boshqaruv
        /// <summary>
        /// Agar bu mahsulot varianti do'konning asosiy (default) varianti bo'lsa,
        /// bu qiymat true bo'ladi.
        /// </summary>
        public bool IsDefault { get; private set; }

        /// <summary>
        /// Bu mahsulot varianti hozirda faol (sotuvda) ekanligini ko'rsatadi.
        /// </summary>
        public bool IsActive { get; private set; }

        // Hisoblangan
        public int AvailableQuantity => StockQuantity - ReservedQuantity;
        public bool IsInStock => AvailableQuantity > 0;
        public bool HasDiscount => CompareAtPrice.HasValue
                                   && CompareAtPrice > Price;

        public static ProductVariant CreateDefault(
            Guid productId,
            string? sku,
            decimal price,
            decimal? compareAtPrice,
            int stockQuantity,
            string? potSize,
            float? heightCm,
            int? ageMonths)
            => new()
            {
                Id = Guid.NewGuid(),
                ProductId = productId,
                Sku = sku ?? string.Empty,
                Price = price,
                CompareAtPrice = compareAtPrice,
                StockQuantity = stockQuantity,
                PotSize = potSize,
                HeightCm = heightCm,
                AgeMonths = ageMonths,
                IsDefault = true,
                IsActive = true
            };

        /// <summary>Qo'shimcha (default bo'lmagan) variant yaratadi — masalan boshqa idish hajmi.</summary>
        public static ProductVariant Create(
            Guid productId,
            string? sku,
            decimal price,
            decimal? compareAtPrice,
            int stockQuantity,
            string? potSize,
            float? heightCm,
            int? ageMonths)
            => new()
            {
                Id = Guid.NewGuid(),
                ProductId = productId,
                Sku = sku ?? string.Empty,
                Price = price,
                CompareAtPrice = compareAtPrice,
                StockQuantity = stockQuantity,
                PotSize = potSize,
                HeightCm = heightCm,
                AgeMonths = ageMonths,
                IsDefault = false,
                IsActive = true
            };

        public void Update(
            decimal price,
            decimal? compareAtPrice,
            int stockQuantity,
            string? potSize,
            float? heightCm,
            int? ageMonths)
        {
            Price = price;
            CompareAtPrice = compareAtPrice;
            StockQuantity = stockQuantity;
            PotSize = potSize;
            HeightCm = heightCm;
            AgeMonths = ageMonths;
        }

        /// <summary>Stok miqdorini mutlaq qiymatga o'rnatadi (seller boshqaruvi).</summary>
        public void AdjustStock(int quantity) => StockQuantity = Math.Max(0, quantity);

        /// <summary>Stokni rezerv qiladi (checkout). Chaqirishdan oldin handler AvailableQuantity'ni tekshiradi.</summary>
        public void Reserve(int quantity) => ReservedQuantity += quantity;

        /// <summary>Rezervni bo'shatadi (buyurtma bekor qilinganda yoki savatdan o'chirilganda).</summary>
        public void ReleaseReservation(int quantity)
            => ReservedQuantity = Math.Max(0, ReservedQuantity - quantity);

        /// <summary>Sotuvni yakunlaydi (yetkazib berilganda): stokdan ham, rezervdan ham ayiradi.</summary>
        public void ConfirmSale(int quantity)
        {
            StockQuantity = Math.Max(0, StockQuantity - quantity);
            ReservedQuantity = Math.Max(0, ReservedQuantity - quantity);
        }

        public void Activate() => IsActive = true;
        public void Deactivate() => IsActive = false;
    }
}
