using Gulafshan.Domain.Entities.Commons;

namespace Gulafshan.Domain.Entities
{
    public sealed class Product : AuditableEntity
    {
        public Guid StoreId { get; private set; }
        public Store Store { get; private set; } = null!;

        // Qaysi kategoriya (= o'simlik turi)
        public Guid CategoryId { get; private set; }
        public Category Category { get; private set; } = null!;

        // Seller bergan nom va tavsif
        public string Name { get; private set; } = string.Empty;
        public string Slug { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public string ShortDescription { get; private set; } = string.Empty;

        public bool IsFeatured { get; private set; }
        public decimal AverageRating { get; private set; }
        public int ReviewCount { get; private set; }
        public int ViewCount { get; private set; }
        public CareGuide? CareGuide { get; private set; }

        private readonly List<ProductMedia> _media = [];
        public IReadOnlyList<ProductMedia> Media => _media.AsReadOnly();
    }
}
