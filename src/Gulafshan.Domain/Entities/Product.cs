using Gulafshan.Domain.Entities.Commons;
using Gulafshan.Domain.Events;

namespace Gulafshan.Domain.Entities
{
    public sealed class Product : AuditableEntity
    {
        private Product() { }

        public Guid StoreId { get; private set; }
        public Store Store { get; private set; } = null!;

        /// <summary>
        /// Bu mahsulot qaysi kategoriya (o'simlik turi) ga
        /// tegishli ekanligini ko'rsatadi.
        /// </summary>
        public Guid CategoryId { get; private set; }
        public Category Category { get; private set; } = null!;

        /// <summary>
        /// Seller o'zi bergan mahsulot nomi. Masalan, "Monstera Deliciosa" yoki "Ficus Lyrata".
        /// </summary>
        public string Name { get; private set; } = string.Empty;

        /// <summary>
        /// URL uchun qulay nom. Masalan, "monstera-deliciosa" yoki "ficus-lyrata".
        /// </summary>
        public string Slug { get; private set; } = string.Empty;

        /// <summary>
        /// Seller tomonidan berilgan mahsulotning batafsil tavsifi.
        /// Masalan, o'simlikning parvarish talablari,
        /// </summary>
        public string Description { get; private set; } = string.Empty;

        /// <summary>
        /// Seller tomonidan berilgan mahsulotning qisqacha tavsifi.
        /// </summary>
        public string ShortDescription { get; private set; } = string.Empty;

        /// <summary>
        /// Bu mahsulotning "featured" (ajratilgan) ekanligini ko'rsatadi.
        /// </summary>
        public bool IsFeatured { get; private set; }

        /// <summary>
        /// Mahsulotning o'rtacha reytingi.
        /// Bu qiymat mijozlarning berilgan reytinglarining o'rtacha qiymatini ifodalaydi.
        /// </summary>
        public decimal AverageRating { get; private set; }

        /// <summary>
        /// Bu mahsulotga berilgan umumiy sharhlar (reytinglar) soni.
        /// </summary>
        public int ReviewCount { get; private set; }

        /// <summary>
        /// Bu mahsulotning umumiy ko'rishlar soni.
        /// Har safar mijoz bu mahsulot sahifasini ko'rganida, bu qiymat oshadi.
        /// </summary>
        public int ViewCount { get; private set; }

        /// <summary>
        /// Sotilgan umumiy dona soni (barcha buyurtmalardagi miqdorlar yig'indisi).
        /// "Ko'p sotilganlar" tartibi shu bo'yicha — ES'da soldCount sifatida indexlanadi.
        /// </summary>
        public int SoldCount { get; private set; }

        /// <summary>
        /// Bu mahsulotga tegishli parvarish qo'llanmasi.
        /// Masalan, o'simlikning parvarish talablari,
        /// sug'orish, yorug'lik, namlik va boshqa parametrlar.
        /// </summary>
        public CareGuide? CareGuide { get; private set; }

        private readonly List<ProductMedia> _media = [];
        public IReadOnlyList<ProductMedia> Media => _media.AsReadOnly();

        private readonly List<ProductVariant> _variants = [];
        public IReadOnlyList<ProductVariant> Variants => _variants.AsReadOnly();

        public static Product Create(
            Guid storeId,
            Guid categoryId,
            string name,
            string slug,
            string description,
            string shortDescription)
        {
            var product = new Product
            {
                Id = Guid.NewGuid(),
                StoreId = storeId,
                CategoryId = categoryId,
                Name = name,
                Slug = slug,
                Description = description,
                ShortDescription = shortDescription
            };

            product.RaiseDomainEvent(new ProductIndexingRequested(product.Id));
            return product;
        }

        public void Update(
            Guid categoryId,
            string name,
            string slug,
            string description,
            string shortDescription)
        {
            CategoryId = categoryId;
            Name = name;
            Slug = slug;
            Description = description;
            ShortDescription = shortDescription;

            RaiseDomainEvent(new ProductIndexingRequested(Id));
        }

        /// <summary>
        /// Soft-delete. Elasticsearch'ga sync bo'ladigan entity bo'lgani uchun o'chirish
        /// tracked entity orqali amalga oshiriladi — shunda outbox yozuvi bitta
        /// tranzaksiyada atomar yoziladi (ExecuteUpdate bilan emas).
        /// </summary>
        public void MarkDeleted()
        {
            IsDeleted = true;
            RaiseDomainEvent(new ProductIndexRemovalRequested(Id));
        }

        /// <summary>
        /// Mahsulot o'zi o'zgarmagan, lekin variantlari (narx/stok) o'zgargani uchun
        /// Elasticsearch hujjatini qayta indexlash kerakligini bildiradi.
        /// </summary>
        public void RequestReindex() => RaiseDomainEvent(new ProductIndexingRequested(Id));

        /// <summary>
        /// Buyurtma berilganda sotilgan dona sonini oshiradi (best-seller signali).
        /// SoldCount ES'da rank bo'lgani uchun qayta indexlash so'raladi.
        /// </summary>
        public void RecordSale(int quantity)
        {
            if (quantity <= 0)
                return;

            SoldCount += quantity;
            RequestReindex();
        }

        /// <summary>
        /// Admin tomonidan "tavsiya etilamiz" (featured) holatini o'rnatadi.
        /// IsFeatured ES'da rank/filtr bo'lgani uchun qayta indexlash so'raladi.
        /// </summary>
        public void SetFeatured(bool isFeatured)
        {
            if (IsFeatured == isFeatured)
                return;

            IsFeatured = isFeatured;
            RequestReindex();
        }

        /// <summary>
        /// Tasdiqlangan sharhlardan qayta hisoblangan reyting va sharhlar sonini o'rnatadi.
        /// Reyting ES facet bo'lgani uchun qayta indexlash ham so'raladi.
        /// </summary>
        public void ApplyRating(decimal averageRating, int reviewCount)
        {
            AverageRating = averageRating;
            ReviewCount = reviewCount;
            RequestReindex();
        }

        /// <summary>
        /// Variant tanlanganda ko'rsatiladigan media tartibini qaytaradi:
        /// variantga xos rasmlar oldinda, keyin umumiy rasmlar.
        /// </summary>
        public IReadOnlyList<ProductMedia> GetMediaForVariant(Guid? variantId)
        {
            var variantSpecific = _media
                .Where(m => variantId.HasValue && m.VariantId == variantId)
                .OrderBy(m => m.SortOrder);

            var common = _media
                .Where(m => m.VariantId == null)
                .OrderBy(m => m.SortOrder);

            return variantSpecific.Concat(common).ToList();
        }
    }
}
