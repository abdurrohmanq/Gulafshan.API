using Gulafshan.Domain.Entities.Commons;
using Gulafshan.Domain.Enums;

namespace Gulafshan.Domain.Entities
{
    public sealed class Payment : AuditableEntity
    {
        private Payment() { }

        /// <summary>
        /// Bu to'lov yoki qaytarish yozuvi qaysi buyurtmaga tegishli ekanligini ko'rsatadi.
        /// </summary>
        public Guid OrderId { get; private set; }
        public Order Order { get; private set; } = null!;

        /// <summary>
        /// Bu yozuv to'lovmi (Payment) 
        /// yoki qaytarishmi (Refund) ekanligini ko'rsatadi.
        /// </summary>
        public PaymentType Type { get; private set; }

        /// <summary>
        /// Bu to'lov qanday usulda amalga oshirilganligini ko'rsatadi.
        /// </summary>
        public PaymentMethod Method { get; private set; }

        /// <summary>
        /// Bu to'lovning miqdori. To'lov uchun bu miqdor musbat bo'ladi,
        /// </summary>
        public decimal Amount { get; private set; }

        // To'lov tizimidan kelgan identifikator
        /// <summary>
        /// Agar bu yozuv to'lovni ifodalayotgan bo'lsa,
        /// bu maydon to'lov tizimidan qaytgan tranzaksiya identifikatorini saqlaydi.
        /// </summary>
        public string? ExternalTransactionId { get; private set; }

        /// <summary>
        /// Payme Kassa (Receipts) API'dagi chek (receipt) identifikatori — <c>receipts.create</c>
        /// natijasi. Refundда <c>receipts.cancel</c> aynan shu id bilan chaqiriladi.
        /// </summary>
        public string? PaymeReceiptId { get; private set; }

        // Status
        public PaymentStatus Status { get; private set; }
        public string? FailureReason { get; private set; }

        // Vaqt
        public DateTime CreatedAtUtc { get; private set; }
        public DateTime? CompletedAtUtc { get; private set; }

        // To'lov yaratish
        public static Payment CreatePayment(
            Guid orderId,
            PaymentMethod method,
            decimal amount)
        {
            return new Payment
            {
                Id = Guid.NewGuid(),
                OrderId = orderId,
                Type = PaymentType.Payment,
                Method = method,
                Amount = amount,
                Status = PaymentStatus.Pending,
                CreatedAtUtc = DateTime.UtcNow
            };
        }

        // Qaytarish yaratish
        public static Payment CreateRefund(
            Guid orderId,
            PaymentMethod method,
            decimal amount,
            string externalTransactionId)
        {
            return new Payment
            {
                Id = Guid.NewGuid(),
                OrderId = orderId,
                Type = PaymentType.Refund,
                Method = method,
                Amount = amount,
                Status = PaymentStatus.Pending,
                ExternalTransactionId = externalTransactionId,
                CreatedAtUtc = DateTime.UtcNow
            };
        }

        /// <summary>Payme chek (receipt) yaratilgach uning id'sini biriktiradi (checkout paytida).</summary>
        public void AttachPaymeReceipt(string receiptId)
        {
            PaymeReceiptId = receiptId;
        }

        // To'lov muvaffaqiyatli
        public void MarkCompleted(string externalTransactionId)
        {
            Status = PaymentStatus.Paid;
            ExternalTransactionId = externalTransactionId;
            CompletedAtUtc = DateTime.UtcNow;
        }

        // To'lov xatolik
        public void MarkFailed(string reason)
        {
            Status = PaymentStatus.Failed;
            FailureReason = reason;
        }

        // Naqd to'lov — yetkazib berganda olinadi
        public void MarkCashCollected()
        {
            Status = PaymentStatus.Paid;
            CompletedAtUtc = DateTime.UtcNow;
        }
    }
}
