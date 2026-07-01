using Gulafshan.Domain.Entities;

namespace Gulafshan.Application.Common.Interfaces;

/// <summary>
/// To'lovni tasdiqlash/bekor qilishning YAGONA joyi (DRY) — admin callback'i ham, Payme kabi
/// to'lov shlyuzlari ham shu orqali. `SaveChanges` chaqirmaydi (chaqiruvchi tranzaksiyasi ichida).
/// </summary>
public interface IPaymentConfirmationService
{
    /// <summary>To'lov → Paid, buyurtma → Confirmed, seller daromadlari yaratiladi. Payment.Order yuklangan bo'lishi shart.</summary>
    Task ConfirmAsync(Payment payment, string externalTransactionId, CancellationToken cancellationToken);

    /// <summary>To'lov → Failed va buyurtma bekor qilinadi (mumkin bo'lsa). Payment.Order yuklangan bo'lishi shart.</summary>
    void Cancel(Payment payment, string reason);

    /// <summary>
    /// Buyurtma to'langach har do'kon egasiga "Yangi buyurtma" bildirishnomasi (DBS — faqat
    /// to'langan buyurtma sellerga boradi). SaveChanges'dan KEYIN chaqiriladi; xatosi asosiy oqimni buzmaydi.
    /// </summary>
    Task NotifyNewOrderAsync(Guid orderId, CancellationToken cancellationToken);
}
