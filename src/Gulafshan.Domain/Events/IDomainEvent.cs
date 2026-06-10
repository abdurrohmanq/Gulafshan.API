namespace Gulafshan.Domain.Events;

/// <summary>
/// Entity ichida sodir bo'lgan biznes hodisasi. Outbox interceptor bu hodisalarni
/// yig'ib, tranzaksiya bilan birga outbox jadvaliga yozadi (eventual consistency).
/// </summary>
public interface IDomainEvent
{
}
