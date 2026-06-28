using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Notifications.Commands.MarkAllAsRead;

internal sealed class MarkAllNotificationsAsReadCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<MarkAllNotificationsAsReadCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        MarkAllNotificationsAsReadCommand request,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        // To'g'ridan-to'g'ri UPDATE — notification ES bilan sinxronlanmaydi, change tracker shart emas.
        await db.Notifications
            .Where(n => n.RecipientUserId == workContext.UserId && !n.IsRead)
            .ExecuteUpdateAsync(
                calls => calls
                    .SetProperty(n => n.IsRead, true)
                    .SetProperty(n => n.ReadAtUtc, now),
                cancellationToken);

        return Result.Updated;
    }
}
