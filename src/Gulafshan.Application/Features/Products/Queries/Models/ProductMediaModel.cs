using Gulafshan.Domain.Enums;

namespace Gulafshan.Application.Features.Products.Queries.Models;

public sealed record ProductMediaModel
{
    public Guid Id { get; init; }
    public Guid? VariantId { get; init; }
    public MediaType Type { get; init; }

    public string OriginalUrl { get; init; } = string.Empty;
    public string? MediumUrl { get; init; }
    public string? ThumbnailUrl { get; init; }

    public string? AltText { get; init; }
    public int? Width { get; init; }
    public int? Height { get; init; }
    public int? DurationSeconds { get; init; }

    public int SortOrder { get; init; }
    public bool IsPrimary { get; init; }
}
