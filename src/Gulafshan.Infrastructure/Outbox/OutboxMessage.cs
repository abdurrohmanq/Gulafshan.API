namespace Gulafshan.Infrastructure.Outbox;

/// <summary>
/// Transactional outbox yozuvi. Domain hodisasi entity o'zgarishi bilan bitta
/// tranzaksiyada yoziladi; background processor uni keyinroq ishlab chiqadi
/// (Elasticsearch'ga sync). Eventual consistency, at-least-once delivery.
/// </summary>
public sealed class OutboxMessage
{
    public Guid Id { get; set; }

    /// <summary>Domain hodisasi turi nomi — masalan, "ProductIndexingRequested".</summary>
    public string Type { get; set; } = default!;

    /// <summary>Hodisaning JSON payload'i.</summary>
    public string Content { get; set; } = default!;

    public DateTimeOffset OccurredOnUtc { get; set; }
    public DateTimeOffset? ProcessedOnUtc { get; set; }
    public string? Error { get; set; }
    public int RetryCount { get; set; }
}
