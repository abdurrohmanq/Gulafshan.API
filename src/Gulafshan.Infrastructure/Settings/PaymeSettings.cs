namespace Gulafshan.Infrastructure.Settings;

public sealed class PaymeSettings
{
    public const string SectionName = "Payme";

    /// <summary>Payme kassa identifikatori (m=...).</summary>
    public string MerchantId { get; init; } = string.Empty;

    /// <summary>Merchant kaliti — Payme callback'larining Basic auth paroli (Paycom:MerchantKey).</summary>
    public string MerchantKey { get; init; } = string.Empty;

    /// <summary>
    /// Kassa (Receipts) API kaliti — merchant-initiated chek amallari uchun (X-Auth: MerchantId:CashboxKey).
    /// Bo'sh bo'lsa receipts API ishlatilmaydi (checkout base64 havolaga qaytadi, refund provayderi xato beradi).
    /// </summary>
    public string CashboxKey { get; init; } = string.Empty;

    /// <summary>Payme checkout bazaviy URL'i (test/prod).</summary>
    public string CheckoutBaseUrl { get; init; } = "https://checkout.test.paycom.uz";

    /// <summary>To'lovdan keyin qaytish URL'i (c=...).</summary>
    public string ReturnUrl { get; init; } = string.Empty;
}
