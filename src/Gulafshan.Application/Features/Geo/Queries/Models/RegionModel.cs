namespace Gulafshan.Application.Features.Geo.Queries.Models;

public sealed record RegionModel
{
    public Guid Id { get; init; }
    public Guid CountryId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string NameRu { get; init; } = string.Empty;
    public string NameEn { get; init; } = string.Empty;
    public string? NameKa { get; init; }
    public string Code { get; init; } = string.Empty;
}
