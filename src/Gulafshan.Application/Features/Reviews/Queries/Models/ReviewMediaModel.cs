using Gulafshan.Domain.Enums;

namespace Gulafshan.Application.Features.Reviews.Queries.Models;

public sealed record ReviewMediaModel
{
    public Guid Id { get; init; }
    public MediaType Type { get; init; }
    public string OriginalUrl { get; init; } = string.Empty;
    public string? ThumbnailUrl { get; init; }
}
