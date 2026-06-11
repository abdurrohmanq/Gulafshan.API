using Gulafshan.Domain.Enums;

namespace Gulafshan.Application.Features.Orders.Queries.Models;

/// <summary>Buyurtmalar ro'yxatidagi qisqa ko'rinish (mijoz uchun).</summary>
public sealed record OrderSummaryModel
{
    public Guid Id { get; init; }
    public string OrderNumber { get; init; } = string.Empty;
    public OrderStatus Status { get; init; }
    public PaymentStatus PaymentStatus { get; init; }
    public decimal Total { get; init; }
    public int ItemCount { get; init; }
    public DateTime PlacedAtUtc { get; init; }
    public string? ThumbnailUrl { get; init; }
}
