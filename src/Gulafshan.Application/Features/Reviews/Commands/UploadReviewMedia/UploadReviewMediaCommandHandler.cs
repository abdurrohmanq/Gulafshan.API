using ErrorOr;
using Gulafshan.Application.Common.Constants;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Errors;
using Gulafshan.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Reviews.Commands.UploadReviewMedia;

internal sealed class UploadReviewMediaCommandHandler(
    IApplicationDbContext db,
    IStorageService storage,
    IWorkContext workContext)
    : IRequestHandler<UploadReviewMediaCommand, ErrorOr<UploadReviewMediaResponse>>
{
    public async Task<ErrorOr<UploadReviewMediaResponse>> Handle(
        UploadReviewMediaCommand request,
        CancellationToken cancellationToken)
    {
        if (workContext.CustomerId is null)
            return Error.Forbidden("Auth.CustomerRequired", "Bu amal uchun customer huquqi talab qilinadi.");

        var customerId = workContext.CustomerId.Value;

        var review = await db.Reviews
            .Include(r => r.Media)
            .FirstOrDefaultAsync(
                r => r.Id == request.ReviewId && r.CustomerId == customerId,
                cancellationToken);

        if (review is null)
            return DomainErrors.Review.NotFound;

        var folder = $"reviews/{review.Id}";
        ReviewMedia media;

        if (MediaLimits.IsImage(request.ContentType))
        {
            var imageCount = review.Media.Count(m => m.Type == MediaType.Image);
            if (imageCount >= MediaLimits.MaxImagesPerReview)
                return DomainErrors.Media.ReviewImageLimitReached;

            var uploaded = await storage.UploadImageAsync(
                request.FileStream, request.FileName, folder, cancellationToken);

            media = ReviewMedia.CreateImage(
                review.Id,
                storage.GetPublicUrl(uploaded.OriginalPath),
                storage.GetPublicUrl(uploaded.MediumPath),
                storage.GetPublicUrl(uploaded.ThumbnailPath),
                uploaded.FileSizeBytes,
                uploaded.Width,
                uploaded.Height,
                review.Media.Count);
        }
        else
        {
            var videoCount = review.Media.Count(m => m.Type == MediaType.Video);
            if (videoCount >= MediaLimits.MaxVideosPerReview)
                return DomainErrors.Media.ReviewVideoLimitReached;

            var uploaded = await storage.UploadVideoAsync(
                request.FileStream, request.FileName, folder, cancellationToken);

            media = ReviewMedia.CreateVideo(
                review.Id,
                storage.GetPublicUrl(uploaded.FilePath),
                null!,
                uploaded.FileSizeBytes,
                0,
                review.Media.Count);
        }

        db.ReviewMedias.Add(media);
        await db.SaveChangesAsync(cancellationToken);

        return new UploadReviewMediaResponse(
            media.Id,
            media.OriginalUrl,
            media.ThumbnailUrl,
            media.Type);
    }
}
