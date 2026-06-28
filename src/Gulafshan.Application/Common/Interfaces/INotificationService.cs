using Gulafshan.Domain.Enums;

namespace Gulafshan.Application.Common.Interfaces;

/// <summary>
/// Notification yaratishning yagona kirish nuqtasi (DRY). Avval bazaga saqlaydi,
/// keyin real-time yetkazish uchun dispatcher'ga beradi. Har turdagi xabar uchun generic.
/// </summary>
public interface INotificationService
{
    /// <summary>Bitta foydalanuvchiga. `data` — tarjima parametrlari (UI joriy tilda render qiladi).</summary>
    Task CreateAsync(
        Guid recipientUserId,
        NotificationType type,
        string title,
        string message,
        string? actionUrl = null,
        Guid? relatedEntityId = null,
        IReadOnlyDictionary<string, string>? data = null,
        CancellationToken ct = default);

    /// <summary>Ko'p foydalanuvchiga — bitta SaveChanges (bulk insert).</summary>
    Task CreateManyAsync(
        IEnumerable<Guid> recipientUserIds,
        NotificationType type,
        string title,
        string message,
        string? actionUrl = null,
        Guid? relatedEntityId = null,
        IReadOnlyDictionary<string, string>? data = null,
        CancellationToken ct = default);
}
