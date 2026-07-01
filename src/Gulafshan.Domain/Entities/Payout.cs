using Gulafshan.Domain.Entities.Commons;
using Gulafshan.Domain.Enums;

namespace Gulafshan.Domain.Entities;

/// <summary>
/// Sotuvchiga bank orqali to'lov (payout). Available earning'lardan yig'iladi; bank karta
/// snapshot sifatida saqlanadi. Fail bo'lsa earning'lar yana Available ga qaytadi.
/// </summary>
public sealed class Payout : Entity
{
    private readonly List<SellerEarning> _earnings = [];
    private Payout() { }

    public Guid SellerId { get; private set; }
    public Seller Seller { get; private set; } = null!;
    public decimal Amount { get; private set; }

    // Snapshot — keyin o'zgarmaydi
    public string BankCardNumber { get; private set; } = string.Empty;
    public string BankCardHolderName { get; private set; } = string.Empty;

    public PayoutStatus Status { get; private set; }
    public string? ReferenceNumber { get; private set; }
    public string? FailureReason { get; private set; }
    public Guid? ProcessedByAdminId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }

    public IReadOnlyList<SellerEarning> Earnings => _earnings.AsReadOnly();

    /// <summary>Faqat Available earning'lardan yaratiladi (precondition handler'da tekshiriladi).</summary>
    public static Payout Create(
        Guid sellerId, List<SellerEarning> availableEarnings, string cardNumber, string cardHolderName)
    {
        var payout = new Payout
        {
            Id = Guid.NewGuid(),
            SellerId = sellerId,
            Amount = availableEarnings.Sum(e => e.NetAmount),
            BankCardNumber = cardNumber,
            BankCardHolderName = cardHolderName,
            Status = PayoutStatus.Pending,
            CreatedAtUtc = DateTime.UtcNow
        };

        foreach (var earning in availableEarnings)
        {
            earning.AttachToPayout(payout.Id);
            payout._earnings.Add(earning);
        }

        return payout;
    }

    public void Complete(Guid adminId, string referenceNumber)
    {
        Status = PayoutStatus.Completed;
        ProcessedByAdminId = adminId;
        ReferenceNumber = referenceNumber;
        CompletedAtUtc = DateTime.UtcNow;
    }

    public void Fail(string reason)
    {
        Status = PayoutStatus.Failed;
        FailureReason = reason;
        foreach (var earning in _earnings)
            earning.RestoreToAvailable();
    }
}
