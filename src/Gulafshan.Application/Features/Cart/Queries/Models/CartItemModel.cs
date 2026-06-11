namespace Gulafshan.Application.Features.Cart.Queries.Models;

/// <summary>
/// Savatdagi bitta qator — variant, narx, miqdor va stok holati bilan.
/// </summary>
public sealed record CartItemModel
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
    public int Quantity { get; init; }
    public decimal LineTotal { get; init; }

    /// <summary>Hozir mavjud stok (StockQuantity - ReservedQuantity).</summary>
    public int AvailableQuantity { get; init; }

    /// <summary>Variant sotuvda va so'ralgan miqdor mavjud bo'lsa — checkout uchun yaroqli.</summary>
    public bool IsAvailable { get; init; }
}
