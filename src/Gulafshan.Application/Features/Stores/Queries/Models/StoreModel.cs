namespace Gulafshan.Application.Features.Stores.Queries.Models;

public sealed record StoreModel
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;

    public string PhoneNumber { get; init; } = string.Empty;
    public string? Email { get; init; }
    public string? About { get; init; }
    public bool IsActive { get; init; }

    public string? LogoUrl { get; init; }
    public string? LogoThumbnailUrl { get; init; }

    /// <summary>Do'kon sahifasi orqa fon (cover) rasmi — to'liq URL.</summary>
    public string? CoverImageUrl { get; init; }

    public Guid AddressId { get; init; }
    public string CityName { get; init; } = string.Empty;
    public string District { get; init; } = string.Empty;
    public string Street { get; init; } = string.Empty;
    public string HouseNumber { get; init; } = string.Empty;
}
