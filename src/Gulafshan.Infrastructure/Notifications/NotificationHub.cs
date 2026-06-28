using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Gulafshan.Infrastructure.Notifications;

/// <summary>Strongly-typed SignalR client kontrakti — serverdan clientga chaqiriladi.</summary>
public interface INotificationClient
{
    Task ReceiveNotification(NotificationDto notification);
    Task UpdateUnreadCount(int count);
}

/// <summary>SignalR orqali clientga yuboriladigan notification payload'i.</summary>
public sealed record NotificationDto(
    Guid Id,
    string Type,
    string Title,
    string Message,
    string? ActionUrl,
    string? Data,
    DateTime CreatedAtUtc);

/// <summary>
/// Real-time notification hub'i. Ulanish JWT bilan avtorizatsiya qilinadi; SignalR
/// foydalanuvchini <see cref="UserIdProvider"/> orqali aniqlaydi va shu user guruhiga yuboradi.
/// </summary>
[Authorize]
public sealed class NotificationHub : Hub<INotificationClient>;
