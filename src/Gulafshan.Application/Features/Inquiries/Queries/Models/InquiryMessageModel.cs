using Gulafshan.Domain.Enums;

namespace Gulafshan.Application.Features.Inquiries.Queries.Models;

public sealed record InquiryMediaModel
{
    public Guid Id { get; init; }
    public MediaType Type { get; init; }
    public string OriginalUrl { get; init; } = string.Empty;
    public string? ThumbnailUrl { get; init; }
}

public sealed record InquiryMessageModel
{
    public Guid Id { get; init; }
    public string Content { get; init; } = string.Empty;
    public string SenderName { get; init; } = string.Empty;
    public bool IsSeller { get; init; }
    public bool IsRead { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public IReadOnlyList<InquiryMediaModel> Media { get; init; } = [];
}
