using Gulafshan.Domain.Entities.Commons;

namespace Gulafshan.Domain.Entities
{
    public sealed class ProductInquiry : AuditableEntity
    {
        private readonly List<InquiryMessage> _messages = [];
        private ProductInquiry() { }

        public Guid ProductId { get; private set; }
        public Guid CustomerId { get; private set; }
        public Guid StoreId { get; private set; }

        // Status
        public bool IsAnswered { get; private set; }
        public DateTime LastMessageAtUtc { get; private set; }

        public Product Product { get; private set; } = null!;
        public Customer Customer { get; private set; } = null!;
        public Store Store { get; private set; } = null!;

        public IReadOnlyList<InquiryMessage> Messages => _messages.AsReadOnly();

        public static ProductInquiry Create(Guid productId, Guid customerId, Guid storeId)
            => new()
            {
                Id = Guid.NewGuid(),
                ProductId = productId,
                CustomerId = customerId,
                StoreId = storeId,
                IsAnswered = false,
                LastMessageAtUtc = DateTime.UtcNow
            };

        /// <summary>
        /// Suhbatga yangi xabar qo'shadi. Seller javob bersa IsAnswered=true bo'ladi.
        /// </summary>
        public InquiryMessage AddMessage(string content, string senderName, bool isSeller)
        {
            var message = InquiryMessage.Create(Id, content, senderName, isSeller);
            _messages.Add(message);

            LastMessageAtUtc = DateTime.UtcNow;
            if (isSeller)
                IsAnswered = true;

            return message;
        }
    }
}
