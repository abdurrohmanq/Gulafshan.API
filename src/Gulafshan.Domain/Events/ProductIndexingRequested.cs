namespace Gulafshan.Domain.Events;

/// <summary>
/// Mahsulot yaratildi yoki yangilandi — Elasticsearch'dagi hujjati qayta indexlanishi kerak.
/// </summary>
public sealed record ProductIndexingRequested(Guid ProductId) : IDomainEvent;
