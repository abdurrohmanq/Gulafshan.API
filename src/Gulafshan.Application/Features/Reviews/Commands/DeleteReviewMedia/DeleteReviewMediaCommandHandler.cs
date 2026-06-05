using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Reviews.Commands.DeleteReviewMedia;

internal sealed class DeleteReviewMediaCommandHandler(
    IApplicationDbContext db,
    IStorageService storage,
    IWorkContext workContext)
    : IRequestHandler<DeleteReviewMediaCommand, ErrorOr<Deleted>>
{
    public async Task<ErrorOr<Deleted>> Handle(
        DeleteReviewMediaCommand request,
        CancellationToken cancellationToken)
    {
        if (workContext.CustomerId is null)
            return Error.Forbidden("Auth.CustomerRequired", "Bu amal uchun customer huquqi talab qilinadi.");

        var customerId = workContext.CustomerId.Value;

        var media = await db.ReviewMedias
            .Include(m => m.Review)
            .FirstOrDefaultAsync(
                m => m.Id == request.MediaId
                     && m.ReviewId == request.ReviewId
                     && m.Review.CustomerId == customerId,
                cancellationToken);

        if (media is null)
            return DomainErrors.Media.NotFound;

        var paths = new List<string> { ExtractPath(media.OriginalUrl) };
        if (media.MediumUrl is not null) paths.Add(ExtractPath(media.MediumUrl));
        if (media.ThumbnailUrl is not null) paths.Add(ExtractPath(media.ThumbnailUrl));

        await storage.DeleteManyAsync(paths, cancellationToken);

        db.ReviewMedias.Remove(media);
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
