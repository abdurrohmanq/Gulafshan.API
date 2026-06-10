namespace Gulafshan.Application.Features.Categories.Queries.Models;

public sealed record CategoryTreeModel
{
    public Guid Id { get; init; }
    public Guid? ParentId { get; init; }

    public string Name { get; init; } = string.Empty;
    public string NameRu { get; init; } = string.Empty;
    public string? NameEn { get; init; }
    public string? NameKa { get; init; }

    public string Slug { get; init; } = string.Empty;
    public int SortOrder { get; init; }
    public bool RequiresCareGuide { get; init; }

    public List<CategoryTreeModel> Children { get; init; } = [];
}
