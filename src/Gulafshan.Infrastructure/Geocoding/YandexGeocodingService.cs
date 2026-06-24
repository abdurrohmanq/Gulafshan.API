using System.Globalization;
using System.Text.Json;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Geo.Queries.Models;
using Gulafshan.Infrastructure.Settings;
using Microsoft.Extensions.Options;

namespace Gulafshan.Infrastructure.Geocoding;

/// <summary>
/// Yandex HTTP Geocoder API (server tomonda; brauzer 403 beradi). Toshkent shahri uchun
/// район (tuman) faqat <c>kind=district</c> so'rovida keladi — house/forward javobida yo'q.
/// Shuning uchun район topilmasa qo'shimcha so'rov qilinadi va natijaga birlashtiriladi.
/// </summary>
internal sealed class YandexGeocodingService(
    HttpClient httpClient,
    IOptions<YandexSettings> settings)
    : IGeocodingService
{
    private readonly YandexSettings _settings = settings.Value;

    public Task<GeocodeModel?> GeocodeAsync(string query, CancellationToken cancellationToken)
        => ResolveAsync(Uri.EscapeDataString(query), primaryKind: null, cancellationToken);

    public Task<GeocodeModel?> ReverseGeocodeAsync(double latitude, double longitude, CancellationToken cancellationToken)
        => ResolveAsync(FormatCoords(longitude, latitude), primaryKind: "house", cancellationToken);

    private async Task<GeocodeModel?> ResolveAsync(string geocode, string? primaryKind, CancellationToken cancellationToken)
    {
        using var primary = await SendAsync(geocode, primaryKind, cancellationToken);
        if (primary is null)
            return null;

        var model = Parse(primary.RootElement);
        if (model is null || !string.IsNullOrEmpty(model.District))
            return model;

        // район (tuman) alohida kind=district so'rovida — koordinata bo'yicha qidiramiz.
        using var districtDoc = await SendAsync(FormatCoords(model.Longitude, model.Latitude), "district", cancellationToken);
        var district = districtDoc is null ? string.Empty : ExtractFirstDistrict(districtDoc.RootElement);

        return string.IsNullOrEmpty(district) ? model : model with { District = district };
    }

    private async Task<JsonDocument?> SendAsync(string geocode, string? kind, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_settings.GeocoderApiKey))
            return null;

        var kindParam = kind is null ? string.Empty : $"&kind={kind}";
        var url =
            $"{_settings.GeocoderBaseUrl}?apikey={_settings.GeocoderApiKey}&format=json&lang=ru_RU&results=1{kindParam}&geocode={geocode}";

        using var response = await httpClient.GetAsync(url, cancellationToken);
        if (!response.IsSuccessStatusCode)
            return null;

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        return await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
    }

    private static GeocodeModel? Parse(JsonElement root)
    {
        var geoObject = FirstGeoObject(root);
        if (geoObject is null)
            return null;

        var (latitude, longitude) = ParsePoint(geoObject.Value);
        var meta = geoObject.Value.GetProperty("metaDataProperty").GetProperty("GeocoderMetaData");
        var components = meta.GetProperty("Address").GetProperty("Components");

        return new GeocodeModel
        {
            Latitude = latitude,
            Longitude = longitude,
            FullText = meta.TryGetProperty("text", out var text) ? text.GetString() ?? string.Empty : string.Empty,
            Region = ComponentByKind(components, "province"),
            City = ComponentByKind(components, "locality"),
            District = ComponentByKind(components, "district"),
            Street = ComponentByKind(components, "street"),
            House = ComponentByKind(components, "house")
        };
    }

    private static JsonElement? FirstGeoObject(JsonElement root)
    {
        if (!root.TryGetProperty("response", out var response) ||
            !response.TryGetProperty("GeoObjectCollection", out var collection) ||
            !collection.TryGetProperty("featureMember", out var members) ||
            members.GetArrayLength() == 0)
            return null;

        return members[0].GetProperty("GeoObject");
    }

    private static (double Lat, double Lng) ParsePoint(JsonElement geoObject)
    {
        var pos = geoObject.GetProperty("Point").GetProperty("pos").GetString() ?? string.Empty;
        var parts = pos.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 2)
            return (0, 0);

        // Yandex "pos" tartibi: longitude latitude
        var lng = double.Parse(parts[0], CultureInfo.InvariantCulture);
        var lat = double.Parse(parts[1], CultureInfo.InvariantCulture);
        return (lat, lng);
    }

    /// <summary>Oxirgi mos kelgan komponent (eng aniq). province bir necha marta bo'lishi mumkin.</summary>
    private static string ComponentByKind(JsonElement components, string kind)
    {
        var value = string.Empty;
        foreach (var component in components.EnumerateArray())
        {
            if (component.GetProperty("kind").GetString() == kind)
                value = component.GetProperty("name").GetString() ?? value;
        }
        return value;
    }

    /// <summary>Birinchi "district" — район (махалля emas, u ikkinchi district bo'lib keladi).</summary>
    private static string ExtractFirstDistrict(JsonElement root)
    {
        var geoObject = FirstGeoObject(root);
        if (geoObject is null)
            return string.Empty;

        var components = geoObject.Value
            .GetProperty("metaDataProperty").GetProperty("GeocoderMetaData")
            .GetProperty("Address").GetProperty("Components");

        foreach (var component in components.EnumerateArray())
        {
            if (component.GetProperty("kind").GetString() == "district")
                return component.GetProperty("name").GetString() ?? string.Empty;
        }
        return string.Empty;
    }

    private static string FormatCoords(double longitude, double latitude)
        => $"{longitude.ToString(CultureInfo.InvariantCulture)},{latitude.ToString(CultureInfo.InvariantCulture)}";
}
