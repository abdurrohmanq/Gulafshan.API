using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Common.Services;

/// <summary>
/// <see cref="ICategoryAttributeResolver"/> implementatsiyasi. Kategoriya daraxti kichik
/// bo'lgani uchun (Id, ParentId) juftliklari bir marta yuklanadi va xotirada ancestor
/// zanjiri quriladi; so'ng o'sha kategoriyalarning atributlari olinadi.
/// TODO: kategoriya daraxtini IMemoryCache bilan keshlash mumkin.
/// </summary>
internal sealed class CategoryAttributeResolver(IApplicationDbContext db)
    : ICategoryAttributeResolver
{
    public async Task<IReadOnlyList<CategoryAttribute>> GetInheritedAttributesAsync(
        Guid categoryId,
        CancellationToken cancellationToken)
    {
        var links = await db.Categories
            .AsNoTracking()
            .Select(c => new { c.Id, c.ParentId })
            .ToListAsync(cancellationToken);

        var parentOf = links.ToDictionary(c => c.Id, c => c.ParentId);

        var chain = new List<Guid>();
        Guid? current = categoryId;
        while (current is not null && !chain.Contains(current.Value))
        {
            chain.Add(current.Value);
            current = parentOf.GetValueOrDefault(current.Value);
        }

        return await db.CategoryAttributes
            .AsNoTracking()
            .Where(a => chain.Contains(a.CategoryId))
            .OrderBy(a => a.SortOrder)
            .ThenBy(a => a.Name)
            .ToListAsync(cancellationToken);
    }
}
