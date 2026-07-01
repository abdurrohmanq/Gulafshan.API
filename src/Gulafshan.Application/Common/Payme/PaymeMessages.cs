using System.Text.Json;
using System.Text.Json.Serialization;

namespace Gulafshan.Application.Common.Payme;

/// <summary>Payme'dan kelgan JSON-RPC so'rov. `id` va `params` xom JSON (echo/parse uchun).</summary>
public sealed class PaymeMerchantRequest
{
    [JsonPropertyName("method")]
    public string? Method { get; set; }

    [JsonPropertyName("id")]
    public JsonElement Id { get; set; }

    [JsonPropertyName("params")]
    public JsonElement Params { get; set; }
}

/// <summary>Payme'ga qaytariladigan JSON-RPC javob (result YOKI error).</summary>
public sealed class PaymeMerchantResponse
{
    [JsonPropertyName("jsonrpc")]
    public string JsonRpc { get; set; } = "2.0";

    [JsonPropertyName("id")]
    public object? Id { get; set; }

    [JsonPropertyName("result")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public object? Result { get; set; }

    [JsonPropertyName("error")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PaymeMerchantError? Error { get; set; }
}

public sealed class PaymeMerchantError
{
    [JsonPropertyName("code")]
    public int Code { get; set; }

    [JsonPropertyName("message")]
    public PaymeLanguage Message { get; set; } = new();

    [JsonPropertyName("data")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Data { get; set; }
}

/// <summary>Payme xato xabari uch tilda.</summary>
public sealed class PaymeLanguage
{
    [JsonPropertyName("ru")]
    public string? Ru { get; set; }

    [JsonPropertyName("uz")]
    public string? Uz { get; set; }

    [JsonPropertyName("en")]
    public string? En { get; set; }
}
