using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Categories.Queries.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Categories.Queries.GetCategoryTree;

internal sealed class GetCategoryTreeQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetCategoryTreeQuery, ErrorOr<List<CategoryTreeModel>>>
{
    public async Task<ErrorOr<List<CategoryTreeModel>>> Handle(
        GetCategoryTreeQuery request,
        CancellationToken cancellationToken)
    {
        var categories = await db.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.SortOrder)
            .Select(c => new CategoryTreeModel
            {
                Id = c.Id,
                ParentId = c.ParentId,
                Name = c.Name,
                NameRu = c.NameRu,
                NameEn = c.NameEn,
                NameKa = c.NameKa,
                Slug = c.Slug,
                SortOrder = c.SortOrder,
                RequiresCareGuide = c.RequiresCareGuide
            })
            .ToListAsync(cancellationToken);

        var byParent = categories.ToLookup(c => c.ParentId);

        foreach (var category in categories)
            category.Children.AddRange(byParent[category.Id]);

        return byParent[null].ToList();
    }
}
