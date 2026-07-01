namespace Gulafshan.Application.Features.Payouts.Queries.GetPendingPayouts;

/// <summary>To'lanishi kerak bo'lgan sotuvchi: Available daromadlari jami + soni.</summary>
public sealed record PendingPayoutModel
{
    public Guid SellerId { get; init; }
    public string SellerName { get; init; } = string.Empty;
    public string StoreName { get; init; } = string.Empty;
    public decimal AvailableAmount { get; init; }
    public int EarningCount { get; init; }
}
