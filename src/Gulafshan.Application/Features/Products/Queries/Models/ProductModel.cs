namespace Gulafshan.Application.Features.Products.Queries.Models;

public sealed record ProductModel
{
    public Guid Id { get; init; }

    public Guid StoreId { get; init; }
    public string StoreName { get; init; } = string.Empty;

    public Guid CategoryId { get; init; }
    public string CategoryName { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string ShortDescription { get; init; } = string.Empty;

    public decimal? Price { get; init; }
    public decimal? CompareAtPrice { get; init; }
    public bool IsInStock { get; init; }

    public string? ThumbnailUrl { get; init; }

    public decimal AverageRating { get; init; }
    public int ReviewCount { get; init; }
    public bool IsFeatured { get; init; }
}
