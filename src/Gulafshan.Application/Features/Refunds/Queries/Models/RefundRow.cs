using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Enums;

namespace Gulafshan.Application.Features.Refunds.Queries.Models;

/// <summary>DB'dan o'qiladigan xom qator (enum'lar + media path'lar). Keyin RefundModel'ga map qilinadi.</summary>
internal sealed class RefundRow
{
    public Guid Id { get; init; }
    public Guid OrderItemId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public RefundReason Reason { get; init; }
    public string Description { get; init; } = string.Empty;
    public decimal RequestedAmount { get; init; }
    public RefundStatus Status { get; init; }
    public string? ReviewerNote { get; init; }
    public List<string> MediaPaths { get; init; } = [];
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? ReviewedAtUtc { get; init; }
}

internal static class RefundRowMapper
{
    /// <summary>Xom qatorlarni RefundModel'ga (enum→string, media path→public URL) aylantiradi.</summary>
    public static IReadOnlyList<RefundModel> ToRefundModels(this List<RefundRow> rows, IStorageService storage)
        => rows.Select(r => new RefundModel
        {
            Id = r.Id,
            OrderItemId = r.OrderItemId,
            ProductName = r.ProductName,
            Reason = r.Reason.ToString(),
            Description = r.Description,
            RequestedAmount = r.RequestedAmount,
            Status = r.Status.ToString(),
            ReviewerNote = r.ReviewerNote,
            MediaUrls = r.MediaPaths.Select(storage.GetPublicUrl).ToList(),
            CreatedAtUtc = r.CreatedAtUtc,
            ReviewedAtUtc = r.ReviewedAtUtc
        }).ToList();
}
