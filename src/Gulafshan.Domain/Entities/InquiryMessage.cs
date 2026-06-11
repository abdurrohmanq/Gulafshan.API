using Gulafshan.Domain.Entities.Commons;

namespace Gulafshan.Domain.Entities
{
    public sealed class InquiryMessage : AuditableEntity
    {
        private readonly List<InquiryMedia> _media = [];
        private InquiryMessage() { }

        public Guid InquiryId { get; private set; }
        public ProductInquiry Inquiry { get; private set; } = null!;

        /// <summary>
        /// Mijoz yoki seller tomonidan yuborilgan matnli xabar.
        /// </summary>
        public string Content { get; private set; } = string.Empty;

        /// <summary>
        /// Xabarni yuborgan shaxsning ismi. Bu mijoz yoki seller bo'lishi mumkin.
        /// </summary>
        public string SenderName { get; private set; } = string.Empty;

        /// <summary>
        /// Xabarni yuborgan shaxsning roli. Bu mijoz yoki seller bo'lishi mumkin.
        /// </summary>
        public bool IsSeller { get; private set; }

        /// <summary>
        /// Bu xabar mijoz tomonidan o'qilganmi yoki yo'qmi.
        /// Seller uchun bu xabarni o'qiganligini ko'rsatadi.
        /// </summary>
        public bool IsRead { get; private set; }

        public IReadOnlyList<InquiryMedia> Media => _media.AsReadOnly();

        internal static InquiryMessage Create(
            Guid inquiryId,
            string content,
            string senderName,
            bool isSeller)
            => new()
            {
                Id = Guid.NewGuid(),
                InquiryId = inquiryId,
                Content = content,
                SenderName = senderName,
                IsSeller = isSeller,
                IsRead = false
            };

        public void MarkAsRead() => IsRead = true;
    }
}
