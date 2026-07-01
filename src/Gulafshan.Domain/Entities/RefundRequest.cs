using ErrorOr;
using Gulafshan.Domain.Entities.Commons;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;

namespace Gulafshan.Domain.Entities;

/// <summary>
/// Mijozning refund so'rovi (bitta OrderItem uchun). Isbot media majburiy. Faqat Held
/// oynasida yaratiladi; tasdiqlansa earning reverse qilinadi va pul original usul orqali qaytadi.
/// </summary>
public sealed class RefundRequest : Entity
{
    private readonly List<RefundMedia> _media = [];
    private RefundRequest() { }

    public Guid OrderItemId { get; private set; }
    public OrderItem OrderItem { get; private set; } = null!;
    public Guid CustomerId { get; private set; }
    public Customer Customer { get; private set; } = null!;
    public Guid SellerId { get; private set; }
    public Seller Seller { get; private set; } = null!;

    public RefundReason Reason { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public decimal RequestedAmount { get; private set; }

    public RefundStatus Status { get; private set; }
    public string? ReviewerNote { get; private set; }
    public Guid? ReviewedByUserId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? ReviewedAtUtc { get; private set; }
    public DateTime? RefundedAtUtc { get; private set; }

    public IReadOnlyList<RefundMedia> Media => _media.AsReadOnly();

    public static RefundRequest Create(
        Guid orderItemId, Guid customerId, Guid sellerId,
        RefundReason reason, string description, decimal requestedAmount)
        => new()
        {
            Id = Guid.NewGuid(),
            OrderItemId = orderItemId,
            CustomerId = customerId,
            SellerId = sellerId,
            Reason = reason,
            Description = description,
            RequestedAmount = requestedAmount,
            Status = RefundStatus.Pending,
            CreatedAtUtc = DateTime.UtcNow
        };

    public ErrorOr<Success> Approve(Guid reviewerId, string? note = null)
    {
        if (Status != RefundStatus.Pending)
            return DomainErrors.Refund.AlreadyReviewed;
        Status = RefundStatus.Approved;
        ReviewedByUserId = reviewerId;
        ReviewerNote = note;
        ReviewedAtUtc = DateTime.UtcNow;
        return Result.Success;
    }

    public ErrorOr<Success> Reject(Guid reviewerId, string note)
    {
        if (Status != RefundStatus.Pending)
            return DomainErrors.Refund.AlreadyReviewed;
        Status = RefundStatus.Rejected;
        ReviewedByUserId = reviewerId;
        ReviewerNote = note;
        ReviewedAtUtc = DateTime.UtcNow;
        return Result.Success;
    }

    public void MarkRefunded()
    {
        Status = RefundStatus.Refunded;
        RefundedAtUtc = DateTime.UtcNow;
    }

    public RefundMedia AddMedia(string url, string? thumbnailUrl)
    {
        var media = RefundMedia.Create(Id, url, thumbnailUrl, _media.Count);
        _media.Add(media);
        return media;
    }
}

/// <summary>Refund so'roviga biriktirilgan isbot (rasm/video).</summary>
public sealed class RefundMedia : Entity
{
    private RefundMedia() { }

    public Guid RefundRequestId { get; private set; }
    public string Url { get; private set; } = string.Empty;
    public string? ThumbnailUrl { get; private set; }
    public int SortOrder { get; private set; }

    internal static RefundMedia Create(Guid refundRequestId, string url, string? thumbnailUrl, int sortOrder)
        => new()
        {
            Id = Guid.NewGuid(),
            RefundRequestId = refundRequestId,
            Url = url,
            ThumbnailUrl = thumbnailUrl,
            SortOrder = sortOrder
        };
}
