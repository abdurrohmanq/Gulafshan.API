using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Banners.Queries.Models;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities.Commons;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Banners.Queries.GetBanners;

internal sealed class GetBannersQueryHandler(
    IApplicationDbContext db,
    IStorageService storage,
    IWorkContext workContext)
    : IRequestHandler<GetBannersQuery, ErrorOr<IReadOnlyList<BannerModel>>>
{
    public async Task<ErrorOr<IReadOnlyList<BannerModel>>> Handle(GetBannersQuery request, CancellationToken cancellationToken)
    {
        // Bannerlar oz sonli — Category bilan materialize qilib, xotirada localize qilamiz.
        var banners = await db.Banners
            .AsNoTracking()
            .Include(b => b.Category)
            .OrderBy(b => b.SortOrder)
            .ToListAsync(cancellationToken);

        IReadOnlyList<BannerModel> models = banners.Select(b => new BannerModel
        {
            Id = b.Id,
            CategoryId = b.CategoryId,
            CategoryName = b.Category.GetLocalizedName(workContext.Language),
            ImageUrl = string.IsNullOrEmpty(b.ImagePath) ? string.Empty : storage.GetPublicUrl(b.ImagePath),
            Title = b.Title,
            SortOrder = b.SortOrder,
            IsActive = b.IsActive
        }).ToList();

        return ErrorOrFactory.From(models);
    }
}
