using Gulafshan.Domain.Entities.Commons;

namespace Gulafshan.Domain.Entities
{
    public class Category : LocalizableAuditableEntity
    {
        private readonly List<Category> _children = [];
        private readonly List<CategoryAttribute> _filterAttributes = [];
        private Category() { }
        public string? Description { get; set; }
        public Guid? ParentId { get; private set; }
        public Category? Parent { get; private set; }
        public string Slug { get; private set; } = string.Empty;
        public int SortOrder { get; private set; }
        public bool IsActive { get; private set; }
        public bool RequiresCareGuide { get; private set; }

        // ─── Navigatsiya ───
        public IReadOnlyList<Category> Children => _children.AsReadOnly();
        public IReadOnlyList<CategoryAttribute> FilterAttributes
            => _filterAttributes.AsReadOnly();
    }
}
