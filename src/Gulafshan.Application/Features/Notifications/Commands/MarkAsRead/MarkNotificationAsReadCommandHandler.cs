using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Notifications.Commands.MarkAsRead;

internal sealed class MarkNotificationAsReadCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<MarkNotificationAsReadCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        MarkNotificationAsReadCommand request,
        CancellationToken cancellationToken)
    {
        // Egalik tekshiruvi: faqat o'z bildirishnomasini o'qildi qila oladi — aks holda 404.
        var notification = await db.Notifications
            .FirstOrDefaultAsync(
                n => n.Id == request.NotificationId && n.RecipientUserId == workContext.UserId,
                cancellationToken);

        if (notification is null)
            return DomainErrors.Notification.NotFound;

        notification.MarkAsRead();
        await db.SaveChangesAsync(cancellationToken);

        return Result.Updated;
    }
}
