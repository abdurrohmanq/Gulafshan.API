namespace Gulafshan.Application.Features.Earnings.Queries.GetSellerEarnings;

public sealed record SellerEarningModel
{
    public Guid Id { get; init; }
    public Guid OrderItemId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public decimal GrossAmount { get; init; }
    public decimal CommissionAmount { get; init; }
    public decimal NetAmount { get; init; }
    public string Status { get; init; } = string.Empty;
    public DateTime? AvailableAtUtc { get; init; }
    public DateTime CreatedAtUtc { get; init; }
}
