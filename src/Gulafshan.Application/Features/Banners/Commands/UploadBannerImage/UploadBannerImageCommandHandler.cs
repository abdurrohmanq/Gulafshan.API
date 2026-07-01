using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Banners.Commands.UploadBannerImage;

internal sealed class UploadBannerImageCommandHandler(
    IApplicationDbContext db,
    IStorageService storage)
    : IRequestHandler<UploadBannerImageCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(UploadBannerImageCommand request, CancellationToken cancellationToken)
    {
        var banner = await db.Banners
            .FirstOrDefaultAsync(b => b.Id == request.BannerId, cancellationToken);
        if (banner is null)
            return DomainErrors.Banner.NotFound;

        var uploaded = await storage.UploadImageAsync(
            request.FileStream, request.FileName, "banners", cancellationToken);

        var previousImage = banner.ImagePath;
        banner.SetImage(uploaded.OriginalPath);
        await db.SaveChangesAsync(cancellationToken);

        // Eski rasmni yangisi saqlangач o'chiramiz (bo'lsa).
        if (!string.IsNullOrEmpty(previousImage))
            await storage.DeleteAsync(previousImage, cancellationToken);

        return Result.Success;
    }
}
