using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Categories.Queries.Models;
using Gulafshan.Domain.Entities;
using Gulafshan.Paging;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Categories.Queries.GetCategories;

internal sealed class GetCategoriesQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetCategoriesQuery, ErrorOr<PagedList<CategoryModel>>>
{
    public async Task<ErrorOr<PagedList<CategoryModel>>> Handle(
        GetCategoriesQuery request,
        CancellationToken cancellationToken)
    {
        var result = await db.Categories
            .AsNoTracking()
            .ToPagedListAsync<Category, CategoryModel>(
                request,
                q => q.Select(c => new CategoryModel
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
                }));

        return result;
    }
}
