namespace Gulafshan.Domain.Events;

/// <summary>
/// Mahsulot o'chirildi (soft-delete) — Elasticsearch'dagi hujjati olib tashlanishi kerak.
/// </summary>
public sealed record ProductIndexRemovalRequested(Guid ProductId) : IDomainEvent;
