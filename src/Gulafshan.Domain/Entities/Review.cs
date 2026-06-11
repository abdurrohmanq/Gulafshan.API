using Gulafshan.Domain.Entities.Commons;
using Gulafshan.Domain.Enums;

namespace Gulafshan.Domain.Entities
{
    // 2. BUYURTMADAN KEYIN — Review (tasdiqlangan sharh)

    public sealed class Review : AuditableEntity
    {
        private readonly List<ReviewMedia> _media = [];
        private Review() { }

        public Guid CustomerId { get; private set; }
        public Customer Customer { get; set; } = null!;
        public Guid ProductId { get; private set; }
        public Product Product { get; private set; } = null!;

        // Bu buyurtma orqali sotib olganini isbotlaydi
        public Guid OrderItemId { get; private set; }

        /// <summary>
        /// Bu review uchun berilgan reyting. 1 dan 5 gacha bo'lishi kerak.
        /// </summary>
        public int Rating { get; private set; }

        /// <summary>
        /// Bu review uchun yozilgan matnli sharh. Ixtiyoriy bo'lishi mumkin.
        /// </summary>
        public string? Comment { get; private set; }

        // Tizim belgilaydi
        /// <summary>
        /// Bu review haqiqatan ham buyurtma orqali sotib olingan mahsulotga tegishli ekanligini ko'rsatadi.
        /// </summary>
        public bool IsVerifiedPurchase { get; private set; }
        public ReviewStatus Status { get; private set; }

        public IReadOnlyList<ReviewMedia> Media => _media.AsReadOnly();

        public static Review Create(
            Guid customerId,
            Guid productId,
            Guid orderItemId,
            int rating,
            string? comment = null)
        {
            if (rating < 1 || rating > 5)
                throw new ArgumentOutOfRangeException(nameof(rating));

            return new Review
            {
                Id = Guid.NewGuid(),
                CustomerId = customerId,
                ProductId = productId,
                OrderItemId = orderItemId,
                Rating = rating,
                Comment = comment,
                IsVerifiedPurchase = true,
                Status = ReviewStatus.Pending
            };
        }

        public void Update(int rating, string? comment)
        {
            if (rating < 1 || rating > 5)
                throw new ArgumentOutOfRangeException(nameof(rating));

            Rating = rating;
            Comment = comment;
            // Tahrirlangan sharh qayta moderatsiyaga tushadi.
            Status = ReviewStatus.Pending;
        }

        public void Approve() => Status = ReviewStatus.Approved;
        public void Reject() => Status = ReviewStatus.NotApproved;
    }
}
