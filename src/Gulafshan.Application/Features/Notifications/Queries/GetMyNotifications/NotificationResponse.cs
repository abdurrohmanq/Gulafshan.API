namespace Gulafshan.Application.Features.Notifications.Queries.GetMyNotifications;

public sealed record NotificationResponse(
    Guid Id,
    string Type,
    string Title,
    string Message,
    string? Data,
    string? ActionUrl,
    bool IsRead,
    DateTime CreatedAtUtc);
