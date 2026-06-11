namespace Gulafshan.Application.Features.Inquiries.Queries.Models;

/// <summary>So'rovlar ro'yxatidagi suhbat ko'rinishi (mijoz yoki seller paneli).</summary>
public sealed record InquirySummaryModel
{
    public Guid Id { get; init; }
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public string? ProductThumbnail { get; init; }

    public Guid CustomerId { get; init; }
    public string CustomerName { get; init; } = string.Empty;

    public bool IsAnswered { get; init; }
    public DateTime LastMessageAtUtc { get; init; }
    public string? LastMessagePreview { get; init; }

    /// <summary>Boshqa tomondan o'qilmagan xabarlar soni.</summary>
    public int UnreadCount { get; init; }
}
