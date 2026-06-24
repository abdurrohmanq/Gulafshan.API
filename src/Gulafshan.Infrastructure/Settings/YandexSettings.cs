namespace Gulafshan.Infrastructure.Settings;

public sealed class YandexSettings
{
    public const string SectionName = "Yandex";

    /// <summary>Yandex HTTP Geocoder API kaliti (JavaScript API kalitidan alohida).</summary>
    public string GeocoderApiKey { get; init; } = string.Empty;

    public string GeocoderBaseUrl { get; init; } = "https://geocode-maps.yandex.ru/1.x/";
}
