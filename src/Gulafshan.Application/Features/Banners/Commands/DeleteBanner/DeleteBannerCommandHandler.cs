using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Banners.Commands.DeleteBanner;

internal sealed class DeleteBannerCommandHandler(
    IApplicationDbContext db,
    IStorageService storage)
    : IRequestHandler<DeleteBannerCommand, ErrorOr<Deleted>>
{
    public async Task<ErrorOr<Deleted>> Handle(DeleteBannerCommand request, CancellationToken cancellationToken)
    {
        var banner = await db.Banners
            .FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken);
        if (banner is null)
            return DomainErrors.Banner.NotFound;

        var imagePath = banner.ImagePath;
        db.Banners.Remove(banner);
        await db.SaveChangesAsync(cancellationToken);

        if (!string.IsNullOrEmpty(imagePath))
            await storage.DeleteAsync(imagePath, cancellationToken);

        return Result.Deleted;
    }
}
