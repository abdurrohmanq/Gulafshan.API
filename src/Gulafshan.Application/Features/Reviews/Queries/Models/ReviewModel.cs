using Gulafshan.Domain.Enums;

namespace Gulafshan.Application.Features.Reviews.Queries.Models;

public sealed record ReviewModel
{
    public Guid Id { get; init; }
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public Guid CustomerId { get; init; }
    public string CustomerName { get; init; } = string.Empty;

    public int Rating { get; init; }
    public string? Comment { get; init; }
    public bool IsVerifiedPurchase { get; init; }
    public ReviewStatus Status { get; init; }
    public DateTimeOffset CreatedAt { get; init; }

    public IReadOnlyList<ReviewMediaModel> Media { get; init; } = [];
}
