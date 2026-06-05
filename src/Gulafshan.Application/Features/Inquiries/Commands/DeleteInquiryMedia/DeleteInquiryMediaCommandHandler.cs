using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Inquiries.Commands.DeleteInquiryMedia;

internal sealed class DeleteInquiryMediaCommandHandler(
    IApplicationDbContext db,
    IStorageService storage,
    IWorkContext workContext)
    : IRequestHandler<DeleteInquiryMediaCommand, ErrorOr<Deleted>>
{
    public async Task<ErrorOr<Deleted>> Handle(
        DeleteInquiryMediaCommand request,
        CancellationToken cancellationToken)
    {
        if (workContext.CustomerId is null && workContext.StoreId is null)
            return Error.Forbidden("Auth.Required", "Bu amal uchun autentifikatsiya talab qilinadi.");

        var media = await db.InquiryMedias
            .Include(m => m.Message).ThenInclude(msg => msg.Inquiry)
            .FirstOrDefaultAsync(
                m => m.Id == request.MediaId && m.MessageId == request.MessageId,
                cancellationToken);

        if (media is null)
            return DomainErrors.Media.NotFound;

        var isOwner = (media.Message.IsSeller && workContext.StoreId == media.Message.Inquiry.StoreId)
                   || (!media.Message.IsSeller && workContext.CustomerId == media.Message.Inquiry.CustomerId);

        if (!isOwner)
            return Error.Forbidden("Auth.Forbidden", "Bu mediani o'chirish uchun ruxsat yo'q.");

        var paths = new List<string> { ExtractPath(media.OriginalUrl) };
        if (media.MediumUrl is not null) paths.Add(ExtractPath(media.MediumUrl));
        if (media.ThumbnailUrl is not null) paths.Add(ExtractPath(media.ThumbnailUrl));

        await storage.DeleteManyAsync(paths, cancellationToken);

        db.InquiryMedias.Remove(media);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Deleted;
    }

    private static string ExtractPath(string url)
    {
        var uri = new Uri(url);
        var segments = uri.AbsolutePath.TrimStart('/').Split('/', 2);
        return segments.Length == 2 ? segments[1] : uri.AbsolutePath.TrimStart('/');
    }
}
