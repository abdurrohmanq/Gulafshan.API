using System.Text.Json;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Enums;

namespace Gulafshan.Infrastructure.Notifications;

/// <summary>
/// Notification yaratish: avval bazaga (bitta SaveChanges), keyin real-time dispatch.
/// Tartib muhim — baza birlamchi manba, SignalR ikkilamchi.
/// </summary>
internal sealed class NotificationService(
    IApplicationDbContext db,
    INotificationDispatcher dispatcher) : INotificationService
{
    public Task CreateAsync(
        Guid recipientUserId,
        NotificationType type,
        string title,
        string message,
        string? actionUrl = null,
        Guid? relatedEntityId = null,
        IReadOnlyDictionary<string, string>? data = null,
        CancellationToken ct = default)
        => CreateManyAsync([recipientUserId], type, title, message, actionUrl, relatedEntityId, data, ct);

    public async Task CreateManyAsync(
        IEnumerable<Guid> recipientUserIds,
        NotificationType type,
        string title,
        string message,
        string? actionUrl = null,
        Guid? relatedEntityId = null,
        IReadOnlyDictionary<string, string>? data = null,
        CancellationToken ct = default)
    {
        var dataJson = data is { Count: > 0 } ? JsonSerializer.Serialize(data) : null;

        var notifications = recipientUserIds
            .Distinct()
            .Select(userId => Notification.Create(userId, type, title, message, actionUrl, relatedEntityId, dataJson))
            .ToList();

        if (notifications.Count == 0)
            return;

        // 1) Bulk insert — bitta SaveChanges.
        db.Notifications.AddRange(notifications);
        await db.SaveChangesAsync(ct);

        // 2) Saqlangach — real-time yetkazishga (background kanalga). Xato bo'lsa ham baza buzilmaydi.
        foreach (var notification in notifications)
        {
            await dispatcher.EnqueueAsync(
                new NotificationMessage(
                    notification.Id,
                    notification.RecipientUserId,
                    notification.Type,
                    notification.Title,
                    notification.Message,
                    notification.ActionUrl,
                    notification.Data),
                ct);
        }
    }
}
