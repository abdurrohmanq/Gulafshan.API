using Gulafshan.Domain.Entities.Commons;

namespace Gulafshan.Domain.Entities
{
    public class Category : LocalizableAuditableEntity
    {
        private readonly List<Category> _children = [];
        private readonly List<CategoryAttribute> _filterAttributes = [];
        private Category() { }

        /// <summary>
        /// Tarifi. Masalan, "Bu kategoriya o'simliklarning umumiy turlarini o'z ichiga oladi."
        /// yoki "Bu kategoriya ichida Monstera, Ficus va boshqa o'simliklar mavjud."
        /// </summary>
        public string? Description { get; private set; }
        public Guid? ParentId { get; private set; }
        public Category? Parent { get; private set; }

        /// <summary>
        /// URL uchun qulay nom. Masalan, "plants" yoki "monstera". Bu qiymat URL manzillarida ishlatiladi va
        /// foydalanuvchilar uchun qulay bo'lishi kerak.
        /// </summary>
        public string Slug { get; private set; } = string.Empty;

        /// <summary>
        /// Bu kategoriya sahifalarida va menyularda ko'rsatilish tartibini belgilaydi.
        /// Kichikroq qiymatlar
        /// </summary>
        public int SortOrder { get; private set; }
        public bool IsActive { get; private set; }

        /// <summary>
        /// Bu kategoriya uchun parvarish qo'llanmasi talab qilinadimi yoki yo'qmi.
        /// Agar true bo'lsa, bu kategoriya uchun parvarish qo'llanmasi talab qilinadi.
        /// </summary>
        public bool RequiresCareGuide { get; private set; }

        // ─── Fiskalizatsiya (soliq/Payme cheki uchun) ───
        // Bu qiymatlar mahsulotга emas, KATEGORIYAга (eng oxirgi/barg kategoriya) beriladi;
        // Payme CheckPerformTransaction chekida mahsulotning kategoriyasidan olinadi.

        /// <summary>MXIK (IKPU) — mahsulotning yagona identifikatsion kodi.</summary>
        public string? MxikCode { get; private set; }

        /// <summary>Payme fiskal package_code (o'lchov birligi/qadoq kodi).</summary>
        public string? PackageCode { get; private set; }

        /// <summary>QQS foizi (masalan 12 yoki 0). Null = 0.</summary>
        public decimal? VatPercent { get; private set; }

        // ─── Navigatsiya ───
        public IReadOnlyList<Category> Children => _children.AsReadOnly();
        public IReadOnlyList<CategoryAttribute> FilterAttributes
            => _filterAttributes.AsReadOnly();

        public static Category Create(
            string name,
            string nameRu,
            string? nameEn,
            string? nameKa,
            string slug,
            string? description,
            Guid? parentId,
            int sortOrder,
            bool requiresCareGuide)
            => new()
            {
                Id = Guid.NewGuid(),
                Name = name,
                NameRu = nameRu,
                NameEn = nameEn,
                NameKa = nameKa,
                Slug = slug,
                Description = description,
                ParentId = parentId,
                SortOrder = sortOrder,
                RequiresCareGuide = requiresCareGuide,
                IsActive = true
            };

        public void Update(
            string name,
            string nameRu,
            string? nameEn,
            string? nameKa,
            string slug,
            string? description,
            Guid? parentId,
            int sortOrder,
            bool isActive,
            bool requiresCareGuide)
        {
            Name = name;
            NameRu = nameRu;
            NameEn = nameEn;
            NameKa = nameKa;
            Slug = slug;
            Description = description;
            ParentId = parentId;
            SortOrder = sortOrder;
            IsActive = isActive;
            RequiresCareGuide = requiresCareGuide;
        }

        /// <summary>Fiskal ma'lumotlarni o'rnatadi (odatda eng oxirgi/barg kategoriyaga).</summary>
        public void SetFiscalInfo(string? mxikCode, string? packageCode, decimal? vatPercent)
        {
            MxikCode = mxikCode;
            PackageCode = packageCode;
            VatPercent = vatPercent;
        }
    }
}
