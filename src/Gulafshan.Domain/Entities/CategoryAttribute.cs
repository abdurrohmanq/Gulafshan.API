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
        public string Name { get; private set; } = string.Empty;
        public string Slug { get; private set; } = string.Empty;

        // Filtr turi
        public AttributeType Type { get; private set; }

        // "select" turi uchun mumkin bo'lgan qiymatlar
        // ["Kam", "O'rta", "Ko'p"] yoki ["9 sm", "14 sm", "21 sm"]
        public List<string> Options { get; private set; } = [];

        // "number" turi uchun o'lchov birligi
        public string? Unit { get; private set; }

        // Frontendda qaysi tartibda ko'rinadi
        public int SortOrder { get; private set; }

        // Mahsulot qo'shishda majburiymi?
        public bool IsRequired { get; private set; }

        // Frontendda filtr sifatida ko'rinasinmi?
        public bool IsFilterable { get; private set; }
    }
}
