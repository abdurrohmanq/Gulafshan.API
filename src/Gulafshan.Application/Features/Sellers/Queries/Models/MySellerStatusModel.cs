using Gulafshan.Domain.Enums;

namespace Gulafshan.Application.Features.Sellers.Queries.Models;

/// <summary>Joriy foydalanuvchining sotuvchi arizasi holati (account tugmasi uchun).</summary>
public sealed record MySellerStatusModel
{
    public Guid SellerId { get; init; }
    public Guid StoreId { get; init; }
    public SellerStatus Status { get; init; }
    public string? RejectionReason { get; init; }
    public string StoreName { get; init; } = string.Empty;
    public string StoreSlug { get; init; } = string.Empty;

    /// <summary>Sotuvchining to'liq ismi (header'da ko'rsatish uchun).</summary>
    public string FullName { get; init; } = string.Empty;
}
