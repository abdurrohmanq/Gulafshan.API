using Gulafshan.Domain.Enums;

namespace Gulafshan.Application.Features.Orders.Queries.Models;

/// <summary>Admin buyurtmalar ro'yxatidagi qator — barcha do'konlar bo'ylab.</summary>
public sealed record AdminOrderModel
{
    public Guid Id { get; init; }
    public string OrderNumber { get; init; } = string.Empty;
    public string CustomerName { get; init; } = string.Empty;
    public OrderStatus Status { get; init; }
    public PaymentStatus PaymentStatus { get; init; }
    public string? PaymentMethod { get; init; }
    public decimal Total { get; init; }
    public int ItemCount { get; init; }
    public DateTime PlacedAtUtc { get; init; }
}
