using System.Threading.Channels;
using Gulafshan.Application.Common.Interfaces;

namespace Gulafshan.Infrastructure.Notifications;

/// <summary>
/// In-memory producer/consumer kanali. NotificationService (producer) bu yerga yozadi,
/// <see cref="NotificationDispatchWorker"/> (consumer) o'qib SignalR orqali yuboradi.
/// Singleton — kanal holatini saqlaydi. Bounded + DropOldest: to'lib ketsa eng eski tashlanadi
/// (notification bazada saqlangan, real-time ikkilamchi).
/// </summary>
internal sealed class ChannelNotificationDispatcher : INotificationDispatcher
{
    private readonly Channel<NotificationMessage> _channel =
        Channel.CreateBounded<NotificationMessage>(
            new BoundedChannelOptions(10_000)
            {
                FullMode = BoundedChannelFullMode.DropOldest,
                SingleReader = true
            });

    public ValueTask EnqueueAsync(NotificationMessage message, CancellationToken ct = default)
        => _channel.Writer.WriteAsync(message, ct);

    public ChannelReader<NotificationMessage> Reader => _channel.Reader;
}
