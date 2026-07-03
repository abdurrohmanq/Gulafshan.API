using Gulafshan.Domain.Enums;

namespace Gulafshan.Application.Features.Orders.Queries.Models;

/// <summary>Buyurtmadagi bitta element — buyurtma vaqtidagi snapshot bilan.</summary>
public sealed record OrderItemModel
{
    public Guid Id { get; init; }
    public Guid VariantId { get; init; }
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public string? VariantInfo { get; init; }
    public string? ThumbnailUrl { get; init; }

    public Guid StoreId { get; init; }
    public string StoreName { get; init; } = string.Empty;

    public decimal UnitPrice { get; init; }
    public int Quantity { get; init; }
    public decimal TotalPrice { get; init; }

    public OrderItemStatus Status { get; init; }
    public string? TrackingNumber { get; init; }

    /// <summary>Mijoz bu element uchun sharh yozganmi (tugmani yashirish uchun).</summary>
    public bool HasReview { get; init; }
}
