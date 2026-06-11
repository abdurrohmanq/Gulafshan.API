using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.CategoryAttributes.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.CategoryAttributes.Queries.GetCategoryAttributes;

internal sealed class GetCategoryAttributesQueryHandler(ICategoryAttributeResolver resolver)
    : IRequestHandler<GetCategoryAttributesQuery, ErrorOr<IReadOnlyList<CategoryAttributeModel>>>
{
    public async Task<ErrorOr<IReadOnlyList<CategoryAttributeModel>>> Handle(
        GetCategoryAttributesQuery request,
        CancellationToken cancellationToken)
    {
        var attributes = await resolver.GetInheritedAttributesAsync(
            request.CategoryId, cancellationToken);

        return attributes
            .Select(a => new CategoryAttributeModel
            {
                Id = a.Id,
                CategoryId = a.CategoryId,
                Name = a.Name,
                Slug = a.Slug,
                Type = a.Type,
                Options = a.Options,
                Unit = a.Unit,
                SortOrder = a.SortOrder,
                IsRequired = a.IsRequired,
                IsFilterable = a.IsFilterable
            })
            .ToList();
    }
}
