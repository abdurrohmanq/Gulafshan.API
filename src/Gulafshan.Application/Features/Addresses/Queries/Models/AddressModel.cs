namespace Gulafshan.Application.Features.Addresses.Queries.Models;

/// <summary>Mijoz yetkazib berish manzili — koordinata (ixtiyoriy) bilan.</summary>
public sealed record AddressModel
{
    public Guid Id { get; init; }
    public string Label { get; init; } = string.Empty;
    public Guid CityId { get; init; }
    public string CityName { get; init; } = string.Empty;
    public string RegionName { get; init; } = string.Empty;
    public string District { get; init; } = string.Empty;
    public string Street { get; init; } = string.Empty;
    public string HouseNumber { get; init; } = string.Empty;
    public string? Entrance { get; init; }
    public string? Floor { get; init; }
    public string? Flat { get; init; }
    public string? Doorphone { get; init; }
    public string? ReferencePoint { get; init; }

    /// <summary>Location.Y — xaritadan, ixtiyoriy.</summary>
    public double? Latitude { get; init; }
    /// <summary>Location.X — xaritadan, ixtiyoriy.</summary>
    public double? Longitude { get; init; }

    public bool IsDefault { get; init; }
    public string FullAddress { get; init; } = string.Empty;
}
