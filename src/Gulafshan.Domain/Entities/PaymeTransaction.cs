using Gulafshan.Domain.Entities.Commons;
using Gulafshan.Domain.Enums;

namespace Gulafshan.Domain.Entities;

/// <summary>
/// Payme Checkout merchant tranzaksiyasi — Payme'dan kelgan JSON-RPC tranzaksiya holatini
/// saqlaydi (CreateTransaction/PerformTransaction/CancelTransaction). Bizning Payment'ga bog'lanadi.
/// Vaqtlar Payme talabiga ko'ra Unix millisekundlarda.
/// </summary>
public sealed class PaymeTransaction : Entity
{
    private PaymeTransaction() { }

    /// <summary>Payme tomonidagi tranzaksiya id'si (params.id).</summary>
    public string PaymeTransactionId { get; private set; } = string.Empty;

    public Guid PaymentId { get; private set; }
    public Payment Payment { get; private set; } = null!;

    public Guid OrderId { get; private set; }

    /// <summary>Miqdor — tiyinda (so'm × 100).</summary>
    public long Amount { get; private set; }

    public PaymeTransactionState State { get; private set; }
    public PaymeCancelReason? Reason { get; private set; }

    public long Time { get; private set; }        // params.time (Payme)
    public long CreateTime { get; private set; }
    public long PerformTime { get; private set; }
    public long CancelTime { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    public static PaymeTransaction Create(
        string paymeTransactionId, Guid paymentId, Guid orderId, long amount, long time, long createTime)
        => new()
        {
            Id = Guid.NewGuid(),
            PaymeTransactionId = paymeTransactionId,
            PaymentId = paymentId,
            OrderId = orderId,
            Amount = amount,
            Time = time,
            CreateTime = createTime,
            State = PaymeTransactionState.Created,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

    /// <summary>PerformTransaction — Created holatidan Success'ga.</summary>
    public void Perform(long performTime)
    {
        if (State != PaymeTransactionState.Created)
            return;

        State = PaymeTransactionState.Success;
        PerformTime = performTime;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    /// <summary>CancelTransaction — holatga qarab CanceledAfterCreate yoki CanceledAfterSuccess.</summary>
    public void Cancel(PaymeCancelReason reason, long cancelTime)
    {
        State = State == PaymeTransactionState.Success
            ? PaymeTransactionState.CanceledAfterSuccess
            : PaymeTransactionState.CanceledAfterCreate;

        if (CancelTime == 0)
        {
            CancelTime = cancelTime;
            Reason = reason;
            UpdatedAtUtc = DateTime.UtcNow;
        }
    }

    /// <summary>Muddati o'tgan Created tranzaksiyani avtomatik bekor qiladi.</summary>
    public void CancelByTimeout(long cancelTime)
    {
        if (State != PaymeTransactionState.Created)
            return;

        State = PaymeTransactionState.CanceledAfterCreate;
        Reason = PaymeCancelReason.TransactionTimeout;
        CancelTime = cancelTime;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
