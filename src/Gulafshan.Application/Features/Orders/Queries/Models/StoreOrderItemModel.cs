using Gulafshan.Domain.Enums;

namespace Gulafshan.Application.Features.Orders.Queries.Models;

/// <summary>Sotuvchi paneli uchun: do'konga tegishli buyurtma elementi + yetkazish ma'lumoti.</summary>
public sealed record StoreOrderItemModel
{
    public Guid Id { get; init; }
    public Guid OrderId { get; init; }
    public string OrderNumber { get; init; } = string.Empty;

    public string ProductName { get; init; } = string.Empty;
    public string? VariantInfo { get; init; }
    public decimal UnitPrice { get; init; }
    public int Quantity { get; init; }
    public decimal TotalPrice { get; init; }

    public OrderItemStatus Status { get; init; }
    public string? TrackingNumber { get; init; }
    public DateTime PlacedAtUtc { get; init; }

    // Yetkazish manzili (jo'natish uchun)
    public string CityName { get; init; } = string.Empty;
    public string District { get; init; } = string.Empty;
}
