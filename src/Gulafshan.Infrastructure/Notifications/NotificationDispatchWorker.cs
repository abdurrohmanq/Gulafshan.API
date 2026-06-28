using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Gulafshan.Infrastructure.Notifications;

/// <summary>
/// Kanalni o'qib, har bir notification'ni shu user'ning ochiq SignalR ulanishlariga yuboradi.
/// SignalR xato bersa — log qiladi va davom etadi (notification bazada saqlangan, yo'qolmaydi).
/// </summary>
internal sealed class NotificationDispatchWorker(
    ChannelNotificationDispatcher dispatcher,
    IHubContext<NotificationHub, INotificationClient> hubContext,
    ILogger<NotificationDispatchWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var message in dispatcher.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await hubContext.Clients
                    .User(message.RecipientUserId.ToString())
                    .ReceiveNotification(new NotificationDto(
                        message.NotificationId,
                        message.Type.ToString(),
                        message.Title,
                        message.Message,
                        message.ActionUrl,
                        message.Data,
                        DateTime.UtcNow));
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex,
                    "SignalR notification yuborishda xato; {NotificationId} bazada saqlangan",
                    message.NotificationId);
            }
        }
    }
}
