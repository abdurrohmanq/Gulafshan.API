using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Categories.Commands.CreateCategory;

public sealed record CreateCategoryCommand(
    string Name,
    string NameRu,
    string? NameEn,
    string? NameKa,
    string Slug,
    string? Description,
    Guid? ParentId,
    int SortOrder,
    bool RequiresCareGuide) : IRequest<ErrorOr<Guid>>;
