using ErrorOr;

namespace Gulafshan.Application.Common.Payme;

/// <summary>
/// Payme Kassa (Receipts) API — merchant-initiated chek amallari. Checkout'da chek yaratadi
/// (<c>receipts.create</c>) va refundда chekni bekor qiladi (<c>receipts.cancel</c> — pul kartaga qaytadi).
/// Merchant subscribe API (callback) dan farqli — bu yerda BIZ Payme'ga so'rov qilamiz (X-Auth bilan).
/// </summary>
public interface IPaymeReceiptsService
{
    /// <summary>Kassa API sozlanganmi (CashboxKey mavjudmi).</summary>
    bool IsConfigured { get; }

    /// <summary><c>receipts.create</c> — chek yaratadi, receipt id qaytaradi (checkout uchun).</summary>
    Task<ErrorOr<string>> CreateReceiptAsync(Guid paymentId, long amountTiyin, CancellationToken cancellationToken);

    /// <summary><c>receipts.cancel</c> — chekni bekor qiladi, pul original kartaga qaytadi (refund uchun).</summary>
    Task<ErrorOr<Success>> CancelReceiptAsync(string receiptId, CancellationToken cancellationToken);
}
