using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Banners.Commands.CreateBanner;

internal sealed class CreateBannerCommandHandler(IApplicationDbContext db)
    : IRequestHandler<CreateBannerCommand, ErrorOr<Guid>>
{
    public async Task<ErrorOr<Guid>> Handle(CreateBannerCommand request, CancellationToken cancellationToken)
    {
        var categoryExists = await db.Categories
            .AnyAsync(c => c.Id == request.CategoryId, cancellationToken);
        if (!categoryExists)
            return DomainErrors.Category.NotFound;

        var maxOrder = await db.Banners
            .Select(b => (int?)b.SortOrder)
            .MaxAsync(cancellationToken) ?? 0;

        var banner = Banner.Create(request.CategoryId, request.Title, maxOrder + 1);
        db.Banners.Add(banner);
        await db.SaveChangesAsync(cancellationToken);

        return banner.Id;
    }
}
