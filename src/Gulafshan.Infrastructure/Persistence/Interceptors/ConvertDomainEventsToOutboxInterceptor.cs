using System.Text.Json;
using Gulafshan.Domain.Entities.Commons;
using Gulafshan.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Gulafshan.Infrastructure.Persistence.Interceptors;

/// <summary>
/// SaveChanges paytida tracked entity'lardagi domain hodisalarni yig'ib, ularni
/// outbox yozuvlariga aylantiradi. Outbox insert'lari xuddi shu SaveChanges
/// tranzaksiyasida bajariladi — atomar (entity o'zgarishi + outbox birga yoki birga emas).
/// Commit'dan keyin processor'ni uyg'otadi — bo'sh polling o'rniga deyarli real-time sync.
/// </summary>
internal sealed class ConvertDomainEventsToOutboxInterceptor(OutboxSignal signal)
    : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is not null)
            ConvertDomainEvents(eventData.Context);

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        if (eventData.Context is not null)
            ConvertDomainEvents(eventData.Context);

        return base.SavingChanges(eventData, result);
    }

    // Commit muvaffaqiyatli tugagach (outbox yozuvi endi durable) processor'ni turtamiz.
    public override ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        signal.Notify();
        return base.SavedChangesAsync(eventData, result, cancellationToken);
    }

    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        signal.Notify();
        return base.SavedChanges(eventData, result);
    }

    private static void ConvertDomainEvents(DbContext context)
    {
        var entitiesWithEvents = context.ChangeTracker
            .Entries<Entity>()
            .Select(entry => entry.Entity)
            .Where(entity => entity.DomainEvents.Count > 0)
            .ToList();

        foreach (var entity in entitiesWithEvents)
        {
            foreach (var domainEvent in entity.DomainEvents)
            {
                context.Set<OutboxMessage>().Add(new OutboxMessage
                {
                    Id = Guid.NewGuid(),
                    Type = domainEvent.GetType().Name,
                    Content = JsonSerializer.Serialize(
                        domainEvent, domainEvent.GetType(), OutboxJson.Options),
                    OccurredOnUtc = DateTimeOffset.UtcNow
                });
            }

            entity.ClearDomainEvents();
        }
    }
}
