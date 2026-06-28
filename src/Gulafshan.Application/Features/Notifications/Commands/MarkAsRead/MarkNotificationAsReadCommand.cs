using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Notifications.Commands.MarkAsRead;

public sealed record MarkNotificationAsReadCommand(Guid NotificationId) : IRequest<ErrorOr<Updated>>;
