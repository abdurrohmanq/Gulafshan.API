using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Notifications.Queries.GetUnreadCount;

internal sealed class GetUnreadCountQueryHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<GetUnreadCountQuery, ErrorOr<int>>
{
    public async Task<ErrorOr<int>> Handle(
        GetUnreadCountQuery request,
        CancellationToken cancellationToken)
        => await db.Notifications
            .AsNoTracking()
            .CountAsync(n => n.RecipientUserId == workContext.UserId && !n.IsRead, cancellationToken);
}
