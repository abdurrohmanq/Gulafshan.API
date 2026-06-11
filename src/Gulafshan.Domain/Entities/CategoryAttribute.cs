using Gulafshan.Domain.Entities.Commons;
using Gulafshan.Domain.Enums;

namespace Gulafshan.Domain.Entities
{
    public sealed class CategoryAttribute : Entity
    {
        private CategoryAttribute() { }

        public Guid CategoryId { get; private set; }
        public Category Category { get; private set; } = null!;

        // Filtr nomi (frontendda label sifatida ko'rinadi)
        /// <summary>
        /// Bu filtrning nomi. Masalan, "Rang", "Balandlik", "Toksiklik" yoki "Yosh".
        /// </summary>
        public string Name { get; private set; } = string.Empty;

        /// <summary>
        /// URL uchun qulay nom.
        /// Masalan, "color", "height", "toxicity" yoki "age".
        /// Bu qiymat URL manzillarida ishlatiladi va
        /// </summary>
        public string Slug { get; private set; } = string.Empty;

        // Filtr turi
        /// <summary>
        /// Bu filtrning turi. Masalan, "select", "number" yoki "text".
        /// </summary>
        public AttributeType Type { get; private set; }

        /// <summary>
        /// Bu filtrning "select" turi uchun mumkin bo'lgan qiymatlar ro'yxati.
        /// Masalan, ["Kam", "O'rta", "Ko'p"] yoki ["9 sm", "14 sm", "21 sm"].
        /// </summary>
        public List<string> Options { get; private set; } = [];

        /// <summary>
        /// Bu filtrning "number" turi uchun o'lchov birligi.
        /// Masalan, "sm", "yosh", "toxicity level" yoki "rating".
        /// </summary>
        public string? Unit { get; private set; }

        /// <summary>
        /// Bu filtrning frontendda ko'rsatilish tartibini belgilaydi.
        /// </summary>
        public int SortOrder { get; private set; }

        /// <summary>
        /// Bu filtrning mahsulot qo'shishda majburiymi yoki yo'qmi.
        /// </summary>
        public bool IsRequired { get; private set; }

        /// <summary>
        /// Bu filtrning frontendda filtr sifatida ko'rsatilish kerakligini belgilaydi.
        /// </summary>
        public bool IsFilterable { get; private set; }

        public static CategoryAttribute Create(
            Guid categoryId,
            string name,
            string slug,
            AttributeType type,
            List<string> options,
            string? unit,
            int sortOrder,
            bool isRequired,
            bool isFilterable)
            => new()
            {
                Id = Guid.NewGuid(),
                CategoryId = categoryId,
                Name = name,
                Slug = slug,
                Type = type,
                Options = options,
                Unit = unit,
                SortOrder = sortOrder,
                IsRequired = isRequired,
                IsFilterable = isFilterable
            };

        public void Update(
            string name,
            string slug,
            AttributeType type,
            List<string> options,
            string? unit,
            int sortOrder,
            bool isRequired,
            bool isFilterable)
        {
            Name = name;
            Slug = slug;
            Type = type;
            Options = options;
            Unit = unit;
            SortOrder = sortOrder;
            IsRequired = isRequired;
            IsFilterable = isFilterable;
        }
    }
}
