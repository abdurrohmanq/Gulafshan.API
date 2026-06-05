using ErrorOr;
using Gulafshan.Application.Common.Constants;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Errors;
using Gulafshan.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Inquiries.Commands.UploadInquiryMedia;

internal sealed class UploadInquiryMediaCommandHandler(
    IApplicationDbContext db,
    IStorageService storage,
    IWorkContext workContext)
    : IRequestHandler<UploadInquiryMediaCommand, ErrorOr<UploadInquiryMediaResponse>>
{
    public async Task<ErrorOr<UploadInquiryMediaResponse>> Handle(
        UploadInquiryMediaCommand request,
        CancellationToken cancellationToken)
    {
        if (workContext.CustomerId is null && workContext.StoreId is null)
            return Error.Forbidden("Auth.Required", "Bu amal uchun autentifikatsiya talab qilinadi.");

        var message = await db.InquiryMessages
            .Include(m => m.Media)
            .Include(m => m.Inquiry)
            .FirstOrDefaultAsync(m => m.Id == request.MessageId, cancellationToken);

        if (message is null)
            return DomainErrors.Inquiry.MessageNotFound;

        // Faqat xabar egasi media yuklay oladi
        var isOwner = (message.IsSeller && workContext.StoreId == message.Inquiry.StoreId)
                   || (!message.IsSeller && workContext.CustomerId == message.Inquiry.CustomerId);

        if (!isOwner)
            return Error.Forbidden("Auth.Forbidden", "Bu xabarga media qo'shish uchun ruxsat yo'q.");

        var folder = $"inquiries/{message.InquiryId}/messages/{message.Id}";
        InquiryMedia media;

        if (MediaLimits.IsImage(request.ContentType))
        {
            var imageCount = message.Media.Count(m => m.Type == MediaType.Image);
            if (imageCount >= MediaLimits.MaxImagesPerMessage)
                return DomainErrors.Media.InquiryImageLimitReached;

            var uploaded = await storage.UploadImageAsync(
                request.FileStream, request.FileName, folder, cancellationToken);

            media = InquiryMedia.CreateImage(
                message.Id,
                storage.GetPublicUrl(uploaded.OriginalPath),
                storage.GetPublicUrl(uploaded.MediumPath),
                storage.GetPublicUrl(uploaded.ThumbnailPath),
                uploaded.FileSizeBytes,
                uploaded.Width,
                uploaded.Height,
                message.Media.Count);
        }
        else
        {
            var videoCount = message.Media.Count(m => m.Type == MediaType.Video);
            if (videoCount >= MediaLimits.MaxVideosPerMessage)
                return DomainErrors.Media.InquiryVideoLimitReached;

            var uploaded = await storage.UploadVideoAsync(
                request.FileStream, request.FileName, folder, cancellationToken);

            media = InquiryMedia.CreateVideo(
                message.Id,
                storage.GetPublicUrl(uploaded.FilePath),
                null!,
                uploaded.FileSizeBytes,
                0,
                message.Media.Count);
        }

        db.InquiryMedias.Add(media);
        await db.SaveChangesAsync(cancellationToken);

        return new UploadInquiryMediaResponse(
            media.Id,
            media.OriginalUrl,
            media.ThumbnailUrl,
            media.Type);
    }
}
