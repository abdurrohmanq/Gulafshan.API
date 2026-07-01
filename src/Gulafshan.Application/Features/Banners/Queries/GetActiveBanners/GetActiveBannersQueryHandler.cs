using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Banners.Queries.Models;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities.Commons;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Banners.Queries.GetActiveBanners;

internal sealed class GetActiveBannersQueryHandler(
    IApplicationDbContext db,
    IStorageService storage,
    IWorkContext workContext)
    : IRequestHandler<GetActiveBannersQuery, ErrorOr<IReadOnlyList<ActiveBannerModel>>>
{
    public async Task<ErrorOr<IReadOnlyList<ActiveBannerModel>>> Handle(GetActiveBannersQuery request, CancellationToken cancellationToken)
    {
        var banners = await db.Banners
            .AsNoTracking()
            .Include(b => b.Category)
            .Where(b => b.IsActive && b.ImagePath != string.Empty)
            .OrderBy(b => b.SortOrder)
            .ToListAsync(cancellationToken);

        IReadOnlyList<ActiveBannerModel> models = banners.Select(b => new ActiveBannerModel
        {
            Id = b.Id,
            CategoryId = b.CategoryId,
            CategorySlug = b.Category.Slug,
            CategoryName = b.Category.GetLocalizedName(workContext.Language),
            ImageUrl = storage.GetPublicUrl(b.ImagePath),
            Title = b.Title
        }).ToList();

        return ErrorOrFactory.From(models);
    }
}
