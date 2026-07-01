namespace Gulafshan.Application.Features.Refunds.Queries.Models;

public sealed record RefundModel
{
    public Guid Id { get; init; }
    public Guid OrderItemId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal RequestedAmount { get; init; }
    public string Status { get; init; } = string.Empty;
    public string? ReviewerNote { get; init; }
    public IReadOnlyList<string> MediaUrls { get; init; } = [];
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? ReviewedAtUtc { get; init; }
}
