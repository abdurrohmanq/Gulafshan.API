using Gulafshan.Domain.Enums;

namespace Gulafshan.Application.Features.Payments.Queries.Models;

/// <summary>Admin to'lovlar ro'yxatidagi qator — buyurtma va mijoz bilan.</summary>
public sealed record AdminPaymentModel
{
    public Guid Id { get; init; }
    public Guid OrderId { get; init; }
    public string OrderNumber { get; init; } = string.Empty;
    public string CustomerName { get; init; } = string.Empty;
    public PaymentType Type { get; init; }
    public PaymentMethod Method { get; init; }
    public decimal Amount { get; init; }
    public PaymentStatus Status { get; init; }
    public string? ExternalTransactionId { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? CompletedAtUtc { get; init; }
}
