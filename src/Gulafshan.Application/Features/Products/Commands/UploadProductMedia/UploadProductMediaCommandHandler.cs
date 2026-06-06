using ErrorOr;
using Gulafshan.Application.Common.Constants;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Errors;
using Gulafshan.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Products.Commands.UploadProductMedia;

internal sealed class UploadProductMediaCommandHandler(
    IApplicationDbContext db,
    IStorageService storage,
    IWorkContext workContext)
    : IRequestHandler<UploadProductMediaCommand, ErrorOr<UploadProductMediaResponse>>
{
    public async Task<ErrorOr<UploadProductMediaResponse>> Handle(
        UploadProductMediaCommand request,
        CancellationToken cancellationToken)
    {
        if (workContext.StoreId is null)
            return DomainErrors.Auth.SellerRequired;

        var storeId = workContext.StoreId.Value;

        var product = await db.Products
            .Include(p => p.Media)
            .FirstOrDefaultAsync(
                p => p.Id == request.ProductId && p.StoreId == storeId,
                cancellationToken);

        if (product is null)
            return DomainErrors.Product.NotFound;

        var folder = $"products/{product.Id}";

        ProductMedia media;

        if (MediaLimits.IsImage(request.ContentType))
        {
            var imageCount = product.Media.Count(m => m.Type == MediaType.Image);
            if (imageCount >= MediaLimits.MaxImagesPerProduct)
                return DomainErrors.Media.ImageLimitReached;

            var uploaded = await storage.UploadImageAsync(
                request.FileStream, request.FileName, folder, cancellationToken);

            var sortOrder = product.Media.Count;

            media = ProductMedia.CreateImage(
                product.Id,
                storage.GetPublicUrl(uploaded.OriginalPath),
                storage.GetPublicUrl(uploaded.MediumPath),
                storage.GetPublicUrl(uploaded.ThumbnailPath),
                uploaded.FileSizeBytes,
                uploaded.Width,
                uploaded.Height,
                sortOrder);
        }
        else
        {
            var videoCount = product.Media.Count(m => m.Type == MediaType.Video);
            if (videoCount >= MediaLimits.MaxVideosPerProduct)
                return DomainErrors.Media.VideoLimitReached;

            var uploaded = await storage.UploadVideoAsync(
                request.FileStream, request.FileName, folder, cancellationToken);

            var sortOrder = product.Media.Count;

            media = ProductMedia.CreateVideo(
                product.Id,
                storage.GetPublicUrl(uploaded.FilePath),
                null!,
                uploaded.FileSizeBytes,
                0,
                sortOrder);
        }

        db.ProductMedias.Add(media);
        await db.SaveChangesAsync(cancellationToken);

        return new UploadProductMediaResponse(
            media.Id,
            media.OriginalUrl,
            media.ThumbnailUrl,
            media.Type);
    }
}
