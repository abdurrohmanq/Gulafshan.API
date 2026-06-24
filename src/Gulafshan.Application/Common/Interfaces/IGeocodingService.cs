using Gulafshan.Application.Features.Geo.Queries.Models;

namespace Gulafshan.Application.Common.Interfaces;

/// <summary>
/// Tashqi geokodlash xizmati (Yandex HTTP Geocoder). Brauzer to'g'ridan-to'g'ri chaqira
/// olmaydi (403) — shuning uchun server tomonda proxy qilinadi.
/// </summary>
public interface IGeocodingService
{
    /// <summary>Manzil matni → koordinata + komponentlar. Topilmasa null.</summary>
    Task<GeocodeModel?> GeocodeAsync(string query, CancellationToken cancellationToken);

    /// <summary>Koordinata → manzil komponentlari. Topilmasa null.</summary>
    Task<GeocodeModel?> ReverseGeocodeAsync(double latitude, double longitude, CancellationToken cancellationToken);
}
