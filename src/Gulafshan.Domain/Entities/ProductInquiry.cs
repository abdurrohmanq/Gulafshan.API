using Gulafshan.Domain.Entities.Commons;

namespace Gulafshan.Domain.Entities
{
    public sealed class ProductInquiry : AuditableEntity
    {
        private readonly List<InquiryMessage> _messages = [];

        public Guid ProductId { get; private set; }
        public Guid CustomerId { get; private set; }
        public Guid StoreId { get; private set; }

        // Status
        public bool IsAnswered { get; private set; }
        public DateTime LastMessageAtUtc { get; private set; }

        public Product Product { get; set; } = null!;
        public Customer Customer { get; set; } = null!;
        public Store Store { get; set; } = null!;

        public IReadOnlyList<InquiryMessage> Messages => _messages.AsReadOnly();
    }
}
