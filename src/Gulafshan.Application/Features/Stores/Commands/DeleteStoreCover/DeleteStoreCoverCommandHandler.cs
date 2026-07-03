using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Stores.Commands.DeleteStoreCover;

internal sealed class DeleteStoreCoverCommandHandler(
    IApplicationDbContext db,
    IStorageService storage,
    IWorkContext workContext)
    : IRequestHandler<DeleteStoreCoverCommand, ErrorOr<Deleted>>
{
    public async Task<ErrorOr<Deleted>> Handle(
        DeleteStoreCoverCommand request,
        CancellationToken cancellationToken)
    {
        if (workContext.StoreId is null)
            return DomainErrors.Auth.SellerRequired;

        var store = await db.Stores
            .FirstOrDefaultAsync(s => s.Id == workContext.StoreId.Value, cancellationToken);

        if (store is null)
            return DomainErrors.Store.NotFound;

        var url = store.CoverImageUrl;
        if (url is null)
            return Result.Deleted;

        store.ClearCoverImage();
        await db.SaveChangesAsync(cancellationToken);

        var path = StorePathHelper.ExtractPath(url);
        if (path is not null)
            await storage.DeleteAsync(path, cancellationToken);

        return Result.Deleted;
    }
}
