namespace Gulafshan.Application.Features.Cart.Queries.Models;

/// <summary>
/// Mehmon savati (localStorage) uchun variant ma'lumoti — narx, nom, stok.
/// Miqdor frontendda saqlanadi, bu yerda yo'q.
/// </summary>
public sealed record CartItemPreviewModel
{
    public Guid ProductVariantId { get; init; }
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public string ProductSlug { get; init; } = string.Empty;
    public string? Sku { get; init; }
    public string? PotSize { get; init; }
    public string? ThumbnailUrl { get; init; }

    public Guid StoreId { get; init; }
    public string StoreName { get; init; } = string.Empty;

    public decimal UnitPrice { get; init; }
    public decimal? CompareAtPrice { get; init; }
    public int AvailableQuantity { get; init; }

    /// <summary>Variant hozir sotuvda va stokda bormi.</summary>
    public bool IsAvailable { get; init; }
}
