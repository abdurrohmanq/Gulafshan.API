using ErrorOr;

namespace Gulafshan.Application.Common.Interfaces;

/// <summary>
/// Pulni original to'lov usuli orqali qaytarishning YAGONA joyi (DRY) — refund (return-first) ham,
/// to'langan buyurtmani bekor qilish ham shu orqali. Original Paid to'lovni topadi, provayder (Payme
/// reverse) orqali pulni qaytaradi va refund Payment yozuvini qo'shadi. `SaveChanges` chaqirmaydi.
/// </summary>
public interface IPaymentRefundService
{
    Task<ErrorOr<Success>> RefundAsync(Guid orderId, decimal amount, CancellationToken cancellationToken);
}
