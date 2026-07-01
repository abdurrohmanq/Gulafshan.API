using System.Text.Json.Serialization;

namespace Gulafshan.Application.Common.Payme;

/// <summary>Payme JSON-RPC `params` — tranzaksiya amallari uchun (Create/Perform/Cancel/Check).</summary>
public sealed class PaymeTransactionParams
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("time")]
    public long Time { get; set; }

    [JsonPropertyName("amount")]
    public long Amount { get; set; }

    [JsonPropertyName("account")]
    public PaymeAccount? Account { get; set; }

    [JsonPropertyName("reason")]
    public int? Reason { get; set; }
}

/// <summary>Account maydonlari — checkout URL'ida `ac.payment_id` sifatida uzatilgan.</summary>
public sealed class PaymeAccount
{
    [JsonPropertyName("payment_id")]
    public string? PaymentId { get; set; }
}

/// <summary>GetStatement `params` — vaqt oralig'i (Unix ms).</summary>
public sealed class PaymeStatementParams
{
    [JsonPropertyName("from")]
    public long From { get; set; }

    [JsonPropertyName("to")]
    public long To { get; set; }
}
