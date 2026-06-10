using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Categories.Queries.Models;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Categories.Queries.GetCategoryById;

internal sealed class GetCategoryByIdQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetCategoryByIdQuery, ErrorOr<CategoryModel>>
{
    public async Task<ErrorOr<CategoryModel>> Handle(
        GetCategoryByIdQuery request,
        CancellationToken cancellationToken)
    {
        var category = await db.Categories
            .AsNoTracking()
            .Where(c => c.Id == request.Id)
            .Select(c => new CategoryModel
            {
                Id = c.Id,
                ParentId = c.ParentId,
                Name = c.Name,
                NameRu = c.NameRu,
                NameEn = c.NameEn,
                NameKa = c.NameKa,
                Slug = c.Slug,
                Description = c.Description,
                SortOrder = c.SortOrder,
                IsActive = c.IsActive,
                RequiresCareGuide = c.RequiresCareGuide
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (category is null)
            return DomainErrors.Category.NotFound;

        return category;
    }
}
