namespace Gulafshan.Application.Features.Banners.Queries.Models;

/// <summary>Admin banner ro'yxati elementi (barcha — faol/nofaol).</summary>
public sealed record BannerModel
{
    public Guid Id { get; init; }
    public Guid CategoryId { get; init; }
    public string CategoryName { get; init; } = string.Empty;
    public string ImageUrl { get; init; } = string.Empty;
    public string? Title { get; init; }
    public int SortOrder { get; init; }
    public bool IsActive { get; init; }
}

/// <summary>Bosh sahifa uchun faol banner (public) — kategoriya slug'i navigatsiya uchun.</summary>
public sealed record ActiveBannerModel
{
    public Guid Id { get; init; }
    public Guid CategoryId { get; init; }
    public string CategorySlug { get; init; } = string.Empty;
    public string CategoryName { get; init; } = string.Empty;
    public string ImageUrl { get; init; } = string.Empty;
    public string? Title { get; init; }
}
