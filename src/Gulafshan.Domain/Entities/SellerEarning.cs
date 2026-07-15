using ErrorOr;
using Gulafshan.Domain.Entities.Commons;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;

namespace Gulafshan.Domain.Entities;

/// <summary>
/// Sotuvchi daromadi (ledger). Har OrderItem uchun bitta yozuv: gross − komissiya = net.
/// Hayot davri: Pending → Held (yetkazildi) → Available (hold tugadi) → PaidOut. Refund = Reversed.
/// </summary>
public sealed class SellerEarning : Entity
{
    private SellerEarning() { }

    public Guid SellerId { get; private set; }
    public Seller Seller { get; private set; } = null!;
    public Guid OrderItemId { get; private set; }
    public OrderItem OrderItem { get; private set; } = null!;

    public decimal GrossAmount { get; private set; }
    public decimal CommissionRate { get; private set; }
    public decimal CommissionAmount { get; private set; }
    public decimal NetAmount { get; private set; }

    public EarningStatus Status { get; private set; }
    public DateTime? AvailableAtUtc { get; private set; }  // yetkazilish + hold

    public Guid? PayoutId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public static SellerEarning Create(
        Guid sellerId, Guid orderItemId, decimal grossAmount, decimal commissionRate)
    {
        var commission = Math.Round(grossAmount * commissionRate, 2);
        return new SellerEarning
        {
            Id = Guid.NewGuid(),
            SellerId = sellerId,
            OrderItemId = orderItemId,
            GrossAmount = grossAmount,
            CommissionRate = commissionRate,
            CommissionAmount = commission,
            NetAmount = grossAmount - commission,
            Status = EarningStatus.Pending,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    /// <summary>OrderItem yetkazilganda — hold davri boshlanadi.</summary>
    public void StartHoldPeriod(int holdDays)
    {
        if (Status != EarningStatus.Pending) return;
        Status = EarningStatus.Held;
        AvailableAtUtc = DateTime.UtcNow.AddDays(holdDays);
    }

    /// <summary>Hold tugagach (background worker) — payout ga tayyor.</summary>
    public ErrorOr<Success> Release()
    {
        if (Status != EarningStatus.Held)
            return DomainErrors.Earning.NotHeld;
        if (AvailableAtUtc is null || AvailableAtUtc > DateTime.UtcNow)
            return DomainErrors.Earning.HoldNotExpired;
        Status = EarningStatus.Available;
        return Result.Success;
    }

    /// <summary>
    /// Refund/cancel — Pending (yetkazishdan oldin bekor) yoki Held (refund oynasi) holatidan.
    /// Available/PaidOut'da clawback yo'q (admin qo'lda hal qiladi).
    /// </summary>
    public ErrorOr<Success> Reverse()
    {
        if (Status is not (EarningStatus.Pending or EarningStatus.Held))
            return DomainErrors.Earning.CannotReverse;
        Status = EarningStatus.Reversed;
        return Result.Success;
    }

    public void AttachToPayout(Guid payoutId)
    {
        PayoutId = payoutId;
        Status = EarningStatus.PaidOut;
    }

    /// <summary>Payout muvaffaqiyatsiz bo'lsa — earning yana Available ga qaytadi.</summary>
    public void RestoreToAvailable()
    {
        if (Status != EarningStatus.PaidOut) return;
        Status = EarningStatus.Available;
        PayoutId = null;
    }
}
