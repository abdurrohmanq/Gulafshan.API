using System.Text.Json;

namespace Gulafshan.Infrastructure.Payme;

internal static class PaymeAmount
{
    /// <summary>So'mni tiyinga (×100) aylantiradi — Payme summalari tiyinda.</summary>
    public static long ToTiyin(decimal amount)
        => Convert.ToInt64(Math.Round(amount * 100, 0, MidpointRounding.AwayFromZero));

    public static long NowMilliseconds()
        => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
}

internal static class PaymeJson
{
    /// <summary>Payme `params`'ni parse qilish uchun (case-insensitive; [JsonPropertyName] kalitlarni bog'laydi).</summary>
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);
}
