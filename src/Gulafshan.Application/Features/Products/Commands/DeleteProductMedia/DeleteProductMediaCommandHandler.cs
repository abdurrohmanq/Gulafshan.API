using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Products.Commands.DeleteProductMedia;

internal sealed class DeleteProductMediaCommandHandler(
    IApplicationDbContext db,
    IStorageService storage,
    IWorkContext workContext)
    : IRequestHandler<DeleteProductMediaCommand, ErrorOr<Deleted>>
{
    public async Task<ErrorOr<Deleted>> Handle(
        DeleteProductMediaCommand request,
        CancellationToken cancellationToken)
    {
        if (workContext.StoreId is null)
            return DomainErrors.Auth.SellerRequired;

        var storeId = workContext.StoreId.Value;

        var media = await db.ProductMedias
            .Include(m => m.Product)
            .FirstOrDefaultAsync(
                m => m.Id == request.MediaId
                     && m.ProductId == request.ProductId
                     && m.Product.StoreId == storeId,
                cancellationToken);

        if (media is null)
            return DomainErrors.Media.NotFound;

        var product = media.Product;

        var pathsToDelete = new List<string>();
        pathsToDelete.Add(ExtractPath(media.OriginalUrl));
        if (media.MediumUrl is not null) pathsToDelete.Add(ExtractPath(media.MediumUrl));
        if (media.ThumbnailUrl is not null) pathsToDelete.Add(ExtractPath(media.ThumbnailUrl));

        await storage.DeleteManyAsync(pathsToDelete, cancellationToken);

        db.ProductMedias.Remove(media);
        await db.SaveChangesAsync(cancellationToken);

        if (media.IsPrimary)
        {
            var remaining = await db.ProductMedias
                .Where(m => m.ProductId == request.ProductId)
                .OrderBy(m => m.SortOrder)
                .FirstOrDefaultAsync(cancellationToken);

            if (remaining is not null)
            {
                remaining.SetAsPrimary();
                await db.SaveChangesAsync(cancellationToken);
            }
        }

        // Thumbnail o'zgargan bo'lishi mumkin — ES hujjatini yangilaymiz.
        product.RequestReindex();
        await db.SaveChangesAsync(cancellationToken);

        return Result.Deleted;
    }

    private static string ExtractPath(string url)
    {
        var uri = new Uri(url);
        // AbsolutePath: /bucket-name/products/... → strip leading /bucket/
        var segments = uri.AbsolutePath.TrimStart('/').Split('/', 2);
        return segments.Length == 2 ? segments[1] : uri.AbsolutePath.TrimStart('/');
    }
}
