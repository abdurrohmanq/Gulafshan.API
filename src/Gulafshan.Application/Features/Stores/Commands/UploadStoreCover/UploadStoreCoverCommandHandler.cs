using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Stores.Commands.UploadStoreCover;

internal sealed class UploadStoreCoverCommandHandler(
    IApplicationDbContext db,
    IStorageService storage,
    IWorkContext workContext)
    : IRequestHandler<UploadStoreCoverCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        UploadStoreCoverCommand request,
        CancellationToken cancellationToken)
    {
        if (workContext.StoreId is null)
            return DomainErrors.Auth.SellerRequired;

        var storeId = workContext.StoreId.Value;

        var store = await db.Stores
            .FirstOrDefaultAsync(s => s.Id == storeId, cancellationToken);

        if (store is null)
            return DomainErrors.Store.NotFound;

        var previousUrl = store.CoverImageUrl;

        var uploaded = await storage.UploadImageAsync(
            request.FileStream, request.FileName, $"stores/{storeId}/cover", cancellationToken);

        store.SetCoverImage(storage.GetPublicUrl(uploaded.OriginalPath));
        await db.SaveChangesAsync(cancellationToken);

        // Eski cover faylini yangisi saqlangач o'chiramiz (bo'lsa).
        var previousPath = StorePathHelper.ExtractPath(previousUrl);
        if (previousPath is not null)
            await storage.DeleteAsync(previousPath, cancellationToken);

        return Result.Updated;
    }
}
