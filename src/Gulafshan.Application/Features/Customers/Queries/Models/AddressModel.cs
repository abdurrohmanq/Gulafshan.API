namespace Gulafshan.Application.Features.Customers.Queries.Models;

/// <summary>Mijoz yetkazib berish manzili — checkout'da tanlash/ko'rsatish uchun.</summary>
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
    public string? ReferencePoint { get; init; }
    public bool IsDefault { get; init; }
}
