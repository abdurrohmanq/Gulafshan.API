namespace Gulafshan.Application.Features.Products.Queries.Models;

public sealed record ProductDetailsModel
{
    public Guid Id { get; init; }

    public Guid StoreId { get; init; }
    public string StoreName { get; init; } = string.Empty;
    public string StoreSlug { get; init; } = string.Empty;

    public Guid CategoryId { get; init; }
    public string CategoryName { get; init; } = string.Empty;
    public string CategorySlug { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string ShortDescription { get; init; } = string.Empty;

    public decimal AverageRating { get; init; }
    public int ReviewCount { get; init; }
    public int ViewCount { get; init; }
    public bool IsFeatured { get; init; }

    public CareGuideModel? CareGuide { get; init; }
    public List<ProductMediaModel> Media { get; init; } = [];
    public List<ProductVariantModel> Variants { get; init; } = [];

    public DateTimeOffset CreatedAt { get; init; }
}
