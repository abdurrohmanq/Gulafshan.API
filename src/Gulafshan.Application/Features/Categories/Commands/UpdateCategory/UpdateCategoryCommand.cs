using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Categories.Commands.UpdateCategory;

public sealed record UpdateCategoryCommand(
    Guid Id,
    string Name,
    string NameRu,
    string? NameEn,
    string? NameKa,
    string Slug,
    string? Description,
    Guid? ParentId,
    int SortOrder,
    bool IsActive,
    bool RequiresCareGuide) : IRequest<ErrorOr<Updated>>;
