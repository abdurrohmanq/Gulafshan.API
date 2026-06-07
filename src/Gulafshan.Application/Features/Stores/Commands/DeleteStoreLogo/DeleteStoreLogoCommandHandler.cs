using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Stores.Commands.DeleteStoreLogo;

internal sealed class DeleteStoreLogoCommandHandler(
    IApplicationDbContext db,
    IStorageService storage,
    IWorkContext workContext)
    : IRequestHandler<DeleteStoreLogoCommand, ErrorOr<Deleted>>
{
    public async Task<ErrorOr<Deleted>> Handle(
        DeleteStoreLogoCommand request,
        CancellationToken cancellationToken)
    {
        if (workContext.StoreId is null)
            return DomainErrors.Auth.SellerRequired;

        var storeId = workContext.StoreId.Value;

        var logo = await db.StoreLogos
            .FirstOrDefaultAsync(l => l.StoreId == storeId, cancellationToken);

        if (logo is null)
            return DomainErrors.Store.LogoNotFound;

        var paths = new List<string>();

        var originalPath = ExtractPath(logo.OriginalUrl);
        var mediumPath = ExtractPath(logo.MediumUrl);
        var thumbPath = ExtractPath(logo.ThumbnailUrl);

        if (originalPath is not null) paths.Add(originalPath);
        if (mediumPath is not null) paths.Add(mediumPath);
        if (thumbPath is not null) paths.Add(thumbPath);

        if (paths.Count > 0)
            await storage.DeleteManyAsync(paths, cancellationToken);

        db.StoreLogos.Remove(logo);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Deleted;
    }

    private static string? ExtractPath(string? url)
    {
        if (string.IsNullOrEmpty(url)) return null;
        var uri = new Uri(url);
        var segments = uri.AbsolutePath.TrimStart('/').Split('/', 2);
        return segments.Length == 2 ? segments[1] : null;
    }
}
