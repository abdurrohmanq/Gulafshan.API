using ErrorOr;
using Gulafshan.Domain.Enums;
using MediatR;

namespace Gulafshan.Application.Features.CategoryAttributes.Commands.CreateCategoryAttribute;

public sealed record CreateCategoryAttributeCommand(
    Guid CategoryId,
    string Name,
    string Slug,
    AttributeType Type,
    List<string> Options,
    string? Unit,
    int SortOrder,
    bool IsRequired,
    bool IsFilterable) : IRequest<ErrorOr<Guid>>;
