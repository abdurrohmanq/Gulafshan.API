using ErrorOr;

namespace Gulafshan.Application.Common.Payme;

/// <summary>Payme Checkout — buyurtma uchun Payme to'lov sahifasi URL'ini yaratadi (mijozni yo'naltirish uchun).</summary>
public interface IPaymeCheckoutService
{
    Task<ErrorOr<string>> GenerateCheckoutUrlAsync(Guid orderId, string language, CancellationToken cancellationToken);
}
