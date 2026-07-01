namespace Gulafshan.Application.Common.Payme;

/// <summary>
/// Payme Checkout Merchant API (JSON-RPC) — Payme'dan kelgan callback'larni qayta ishlaydi
/// (CheckPerformTransaction, CreateTransaction, PerformTransaction, CancelTransaction,
/// CheckTransaction, GetStatement). Har doim JSON-RPC javob (HTTP 200) qaytaradi.
/// </summary>
public interface IPaymeMerchantService
{
    /// <summary>Basic auth (Paycom:MerchantKey) tekshiruvi.</summary>
    bool IsAuthorized(string? authorizationHeader);

    /// <summary>So'rov noto'g'ri (method yo'q) — JSON parsing xatosi javobi.</summary>
    PaymeMerchantResponse ParseError(PaymeMerchantRequest? request);

    /// <summary>Avtorizatsiya muvaffaqiyatsiz javobi.</summary>
    PaymeMerchantResponse AuthorizationFailed(PaymeMerchantRequest request);

    /// <summary>Method bo'yicha tegishli amalni bajaradi va JSON-RPC javob qaytaradi.</summary>
    Task<PaymeMerchantResponse> HandleAsync(PaymeMerchantRequest request, CancellationToken cancellationToken);
}
