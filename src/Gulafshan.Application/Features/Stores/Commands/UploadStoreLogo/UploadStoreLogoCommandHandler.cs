using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Stores.Commands.UploadStoreLogo;

internal sealed class UploadStoreLogoCommandHandler(
    IApplicationDbContext db,
    IStorageService storage,
    IWorkContext workContext)
    : IRequestHandler<UploadStoreLogoCommand, ErrorOr<UploadStoreLogoResponse>>
{
    public async Task<ErrorOr<UploadStoreLogoResponse>> Handle(
        UploadStoreLogoCommand request,
        CancellationToken cancellationToken)
    {
        if (workContext.StoreId is null)
            return DomainErrors.Auth.SellerRequired;

        var storeId = workContext.StoreId.Value;

        var store = await db.Stores
            .Include(s => s.Logo)
            .FirstOrDefaultAsync(s => s.Id == storeId, cancellationToken);

        if (store is null)
            return DomainErrors.Store.NotFound;

        // Eski logoni o'chirib tashlash
        if (store.Logo is not null)
        {
            var oldLogo = store.Logo;
            await DeleteLogoFilesAsync(oldLogo, cancellationToken);
            db.StoreLogos.Remove(oldLogo);
        }

        var folder = $"stores/{storeId}/logo";

        var uploaded = await storage.UploadImageAsync(
            request.FileStream, request.FileName, folder, cancellationToken);

        var logo = StoreLogo.Create(
            storeId,
            storage.GetPublicUrl(uploaded.OriginalPath),
            storage.GetPublicUrl(uploaded.MediumPath),
            storage.GetPublicUrl(uploaded.ThumbnailPath),
            uploaded.FileSizeBytes,
            uploaded.Width,
            uploaded.Height);

        db.StoreLogos.Add(logo);
        await db.SaveChangesAsync(cancellationToken);

        return new UploadStoreLogoResponse(
            logo.Id,
            logo.OriginalUrl,
            logo.MediumUrl,
            logo.ThumbnailUrl);
    }

    private async Task DeleteLogoFilesAsync(StoreLogo logo, CancellationToken cancellationToken)
    {
        var paths = new List<string>();

        var originalPath = ExtractPath(logo.OriginalUrl);
        var mediumPath = ExtractPath(logo.MediumUrl);
        var thumbPath = ExtractPath(logo.ThumbnailUrl);

        if (originalPath is not null) paths.Add(originalPath);
        if (mediumPath is not null) paths.Add(mediumPath);
        if (thumbPath is not null) paths.Add(thumbPath);

        if (paths.Count > 0)
            await storage.DeleteManyAsync(paths, cancellationToken);
    }

    private string? ExtractPath(string? url)
    {
        if (string.IsNullOrEmpty(url)) return null;
        var uri = new Uri(url);
        // /bucketName/path => path
        var segments = uri.AbsolutePath.TrimStart('/').Split('/', 2);
        return segments.Length == 2 ? segments[1] : null;
    }
}
