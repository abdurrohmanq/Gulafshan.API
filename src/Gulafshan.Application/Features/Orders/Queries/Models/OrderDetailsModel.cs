using Gulafshan.Domain.Enums;

namespace Gulafshan.Application.Features.Orders.Queries.Models;

/// <summary>Buyurtmaning to'liq ko'rinishi — elementlar, manzil va to'lov holati bilan.</summary>
public sealed record OrderDetailsModel
{
    public Guid Id { get; init; }
    public string OrderNumber { get; init; } = string.Empty;
    public OrderStatus Status { get; init; }
    public PaymentStatus PaymentStatus { get; init; }
    public string? PaymentMethod { get; init; }

    public decimal Subtotal { get; init; }
    public decimal DiscountAmount { get; init; }
    public decimal DeliveryFee { get; init; }
    public decimal Total { get; init; }

    public string? CustomerNote { get; init; }
    public DateTime PlacedAtUtc { get; init; }
    public DateTime? CompletedAtUtc { get; init; }
    public DateTime? CancelledAtUtc { get; init; }

    // Yetkazib berish manzili (snapshot emas — joriy manzil)
    public string CityName { get; init; } = string.Empty;
    public string District { get; init; } = string.Empty;
    public string Street { get; init; } = string.Empty;
    public string HouseNumber { get; init; } = string.Empty;

    public IReadOnlyList<OrderItemModel> Items { get; init; } = [];
}
