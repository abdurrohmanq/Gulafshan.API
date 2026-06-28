using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Notifications.Queries.GetMyNotifications;

internal sealed class GetMyNotificationsQueryHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<GetMyNotificationsQuery, ErrorOr<IReadOnlyList<NotificationResponse>>>
{
    public async Task<ErrorOr<IReadOnlyList<NotificationResponse>>> Handle(
        GetMyNotificationsQuery request,
        CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 100 ? 20 : request.PageSize;

        var rows = await db.Notifications
            .AsNoTracking()
            .Where(n => n.RecipientUserId == workContext.UserId)
            .OrderByDescending(n => n.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(n => new { n.Id, n.Type, n.Title, n.Message, n.Data, n.ActionUrl, n.IsRead, n.CreatedAtUtc })
            .ToListAsync(cancellationToken);

        IReadOnlyList<NotificationResponse> response = rows
            .Select(n => new NotificationResponse(
                n.Id, n.Type.ToString(), n.Title, n.Message, n.Data, n.ActionUrl, n.IsRead, n.CreatedAtUtc))
            .ToList();

        return response.ToErrorOr();
    }
}
