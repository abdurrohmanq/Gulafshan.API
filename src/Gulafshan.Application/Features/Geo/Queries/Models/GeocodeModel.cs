namespace Gulafshan.Application.Features.Geo.Queries.Models;

/// <summary>Geokodlash natijasi — koordinata + ajratilgan manzil komponentlari.</summary>
public sealed record GeocodeModel
{
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public string Region { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string District { get; init; } = string.Empty;
    public string Street { get; init; } = string.Empty;
    public string House { get; init; } = string.Empty;
    public string FullText { get; init; } = string.Empty;
}
