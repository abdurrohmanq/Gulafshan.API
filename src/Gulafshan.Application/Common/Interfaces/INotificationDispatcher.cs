using Gulafshan.Domain.Enums;

namespace Gulafshan.Application.Common.Interfaces;

/// <summary>
/// Saqlangan notification'ni real-time yetkazish uchun background kanalga qo'yadi.
/// Asosiy oqimni (DB yozish) SignalR yuborishdan ajratadi — fire-and-forget.
/// </summary>
public interface INotificationDispatcher
{
    ValueTask EnqueueAsync(NotificationMessage message, CancellationToken ct = default);
}

/// <summary>Background dispatcher'ga uzatiladigan yengil xabar (DBdan emas).</summary>
public sealed record NotificationMessage(
    Guid NotificationId,
    Guid RecipientUserId,
    NotificationType Type,
    string Title,
    string Message,
    string? ActionUrl,
    string? Data);
