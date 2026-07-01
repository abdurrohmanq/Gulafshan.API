namespace Gulafshan.Application.Features.Earnings.Queries.GetSellerBalance;

/// <summary>Sotuvchi balansi: hold'da, to'lovga tayyor (available) va to'langan jami (net).</summary>
public sealed record SellerBalanceModel
{
    public decimal Held { get; init; }
    public decimal Available { get; init; }
    public decimal PaidOut { get; init; }
}
