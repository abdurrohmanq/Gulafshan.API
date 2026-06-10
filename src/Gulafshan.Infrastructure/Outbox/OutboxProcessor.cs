using System.Text.Json;
using Gulafshan.Domain.Events;
using Gulafshan.Infrastructure.Persistence;
using Gulafshan.Infrastructure.Search;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Gulafshan.Infrastructure.Outbox;

/// <summary>
/// Outbox yozuvlarini muntazam ravishda ishlab chiqadi: domain hodisalarni
/// Elasticsearch sync amallariga yo'naltiradi. At-least-once — xatolik bo'lsa
/// yozuv ishlanmagan qoladi va keyingi siklda qayta uriniladi.
/// </summary>
internal sealed class OutboxProcessor(
    IServiceScopeFactory scopeFactory,
    OutboxSignal signal,
    ILogger<OutboxProcessor> logger) : BackgroundService
{
    // Signal o'tkazib yuborilgan holatlar uchun xavfsizlik to'ri (heartbeat).
    private static readonly TimeSpan FallbackInterval = TimeSpan.FromSeconds(30);
    private const int BatchSize = 20;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var succeeded = 0;
            try
            {
                succeeded = await ProcessBatchAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Outbox processing batch failed");
            }

            // To'liq batch MUVAFFAQIYATLI ishlandi — yana yozuvlar bo'lishi mumkin,
            // kutmasdan davom etamiz. Xato bo'lsa (masalan, ES o'chiq) bu yerga
            // tushmaydi — pastda kutib backoff qilamiz, hot loop bo'lmaydi.
            if (succeeded == BatchSize)
                continue;

            // Yangi outbox yozuvi signalini (yoki fallback heartbeat'ni) kutamiz —
            // ish bo'lmaganda DB'ga bormaymiz.
            try
            {
                await signal.WaitAsync(FallbackInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task<int> ProcessBatchAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var indexer = scope.ServiceProvider.GetRequiredService<IProductIndexer>();

        var messages = await db.OutboxMessages
            .Where(m => m.ProcessedOnUtc == null)
            .OrderBy(m => m.OccurredOnUtc)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);

        if (messages.Count == 0)
            return 0;

        var succeeded = 0;
        foreach (var message in messages)
        {
            try
            {
                await DispatchAsync(message, indexer, cancellationToken);
                message.ProcessedOnUtc = DateTimeOffset.UtcNow;
                message.Error = null;
                succeeded++;
            }
            catch (Exception ex)
            {
                message.RetryCount++;
                message.Error = ex.Message;
                logger.LogWarning(ex,
                    "Outbox message {MessageId} ({Type}) failed, retry {Retry}",
                    message.Id, message.Type, message.RetryCount);
            }
        }

        await db.SaveChangesAsync(cancellationToken);
        return succeeded;
    }

    private static Task DispatchAsync(
        OutboxMessage message,
        IProductIndexer indexer,
        CancellationToken cancellationToken)
        => message.Type switch
        {
            nameof(ProductIndexingRequested) =>
                indexer.IndexAsync(ReadProductId(message.Content), cancellationToken),
            nameof(ProductIndexRemovalRequested) =>
                indexer.RemoveAsync(ReadProductId(message.Content), cancellationToken),
            _ => Task.CompletedTask
        };

    private static Guid ReadProductId(string content)
    {
        var payload = JsonSerializer.Deserialize<ProductIdPayload>(content, OutboxJson.Options);
        return payload?.ProductId ?? throw new InvalidOperationException("Outbox payload missing ProductId");
    }

    private sealed record ProductIdPayload(Guid ProductId);
}
