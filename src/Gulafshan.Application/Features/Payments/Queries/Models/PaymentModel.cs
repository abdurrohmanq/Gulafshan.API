using Gulafshan.Domain.Enums;

namespace Gulafshan.Application.Features.Payments.Queries.Models;

public sealed record PaymentModel
{
    public Guid Id { get; init; }
    public Guid OrderId { get; init; }
    public PaymentType Type { get; init; }
    public PaymentMethod Method { get; init; }
    public decimal Amount { get; init; }
    public PaymentStatus Status { get; init; }
    public string? ExternalTransactionId { get; init; }
    public string? FailureReason { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? CompletedAtUtc { get; init; }
}
