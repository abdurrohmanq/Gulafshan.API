namespace Gulafshan.Application.Features.Products.Queries.Models;

public sealed record ProductVariantModel
{
    public Guid Id { get; init; }
    public string Sku { get; init; } = string.Empty;

    public decimal Price { get; init; }
    public decimal? CompareAtPrice { get; init; }

    public int StockQuantity { get; init; }
    public int ReservedQuantity { get; init; }
    public int AvailableQuantity { get; init; }

    public string? PotSize { get; init; }
    public float? HeightCm { get; init; }
    public int? AgeMonths { get; init; }

    public bool IsDefault { get; init; }
    public bool IsActive { get; init; }
}
