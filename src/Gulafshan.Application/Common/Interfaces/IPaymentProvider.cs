using ErrorOr;
using Gulafshan.Domain.Entities;

namespace Gulafshan.Application.Common.Interfaces;

/// <summary>
/// To'lov shlyuzi (Payme/Click) bilan tashqi pul harakati. Hozircha faqat refund (reverse) kerak:
/// pulni original to'lov usuli orqali mijoz kartasiga qaytaradi. Payme shartnomasi ulanmaguncha
/// <see cref="Infrastructure"/>'da simulyatsiya qilinadi (dev), production'da xato qaytaradi.
/// </summary>
public interface IPaymentProvider
{
    /// <summary>
    /// Original to'lovni (reverse) qaytaradi — pul mijoz kartasiga ketadi. Muvaffaqiyat/xato qaytaradi;
    /// muvaffaqiyat bo'lganda chaqiruvchi refund'ni yakunlaydi (earning reverse + MarkRefunded).
    /// </summary>
    Task<ErrorOr<Success>> RefundAsync(Payment originalPayment, decimal amount, CancellationToken cancellationToken);
}
