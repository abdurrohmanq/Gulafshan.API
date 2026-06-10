namespace Gulafshan.Application.Features.Stores.Common;

public sealed record StoreAddressData(
    Guid CityId,
    string District,
    string Street,
    string HouseNumber,
    string? ReferencePoint,
    double? Latitude,
    double? Longitude);
