using Gulafshan.Domain.Enums;

namespace Gulafshan.Application.Features.CategoryAttributes.Queries.Models;

/// <summary>
/// Kategoriya filtri ta'rifi — frontend filtr panelini va mahsulot formasini chizish uchun.
/// </summary>
public sealed record CategoryAttributeModel
{
    public Guid Id { get; init; }
    public Guid CategoryId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public AttributeType Type { get; init; }
    public IReadOnlyList<string> Options { get; init; } = [];
    public string? Unit { get; init; }
    public int SortOrder { get; init; }
    public bool IsRequired { get; init; }
    public bool IsFilterable { get; init; }
}
