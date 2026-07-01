using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Banners.Commands.UpdateBanner;

internal sealed class UpdateBannerCommandHandler(IApplicationDbContext db)
    : IRequestHandler<UpdateBannerCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(UpdateBannerCommand request, CancellationToken cancellationToken)
    {
        var banner = await db.Banners
            .FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken);
        if (banner is null)
            return DomainErrors.Banner.NotFound;

        var categoryExists = await db.Categories
            .AnyAsync(c => c.Id == request.CategoryId, cancellationToken);
        if (!categoryExists)
            return DomainErrors.Category.NotFound;

        // Rasmsiz bannerni faollashtirib bo'lmaydi.
        if (request.IsActive && string.IsNullOrEmpty(banner.ImagePath))
            return DomainErrors.Banner.ImageRequired;

        banner.Update(request.CategoryId, request.Title, request.IsActive, request.SortOrder);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Updated;
    }
}
