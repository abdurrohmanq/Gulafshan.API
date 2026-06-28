using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Notifications.Queries.GetMyNotifications;

/// <summary>Joriy foydalanuvchining bildirishnomalari (eng yangi birinchi).</summary>
public sealed record GetMyNotificationsQuery(int Page = 1, int PageSize = 20)
    : IRequest<ErrorOr<IReadOnlyList<NotificationResponse>>>;
