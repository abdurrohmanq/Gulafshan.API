namespace Gulafshan.Application.Features.Inquiries.Queries.Models;

/// <summary>So'rovning to'liq suhbati — barcha xabarlar bilan.</summary>
public sealed record InquiryDetailsModel
{
    public Guid Id { get; init; }
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;

    public Guid CustomerId { get; init; }
    public string CustomerName { get; init; } = string.Empty;

    public Guid StoreId { get; init; }
    public string StoreName { get; init; } = string.Empty;

    public bool IsAnswered { get; init; }
    public IReadOnlyList<InquiryMessageModel> Messages { get; init; } = [];
}
