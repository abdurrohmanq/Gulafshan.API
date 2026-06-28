using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Notifications.Commands.MarkAllAsRead;

public sealed record MarkAllNotificationsAsReadCommand : IRequest<ErrorOr<Updated>>;
