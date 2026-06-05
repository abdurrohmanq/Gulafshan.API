using Gulafshan.Domain.Entities.Commons;

namespace Gulafshan.Domain.Entities
{
    // ─── ProductAttributeValue — mahsulotning qiymati ───
    // Entity EMAS — oddiy POCO
    public sealed class ProductAttributeValue
    {
        public Guid ProductId { get; private set; }
        public Guid CategoryAttributeId { get; private set; }
        public CategoryAttribute CategoryAttribute { get; private set; } = null!;
        public string Value { get; private set; } = string.Empty;

        private ProductAttributeValue() { }

        public static ProductAttributeValue Create(
            Guid productId,
            Guid categoryAttributeId,
            string value)
        {
            return new ProductAttributeValue
            {
                ProductId = productId,
                CategoryAttributeId = categoryAttributeId,
                Value = value
            };
        }
    }
}
