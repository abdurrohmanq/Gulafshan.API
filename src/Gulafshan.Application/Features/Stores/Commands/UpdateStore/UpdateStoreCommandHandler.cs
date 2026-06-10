using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Stores.Commands.UpdateStore;

internal sealed class UpdateStoreCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<UpdateStoreCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        UpdateStoreCommand request,
        CancellationToken cancellationToken)
    {
        var store = await db.Stores
            .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

        if (store is null)
            return DomainErrors.Store.NotFound;

        if (!workContext.IsAdmin && workContext.StoreId != store.Id)
            return DomainErrors.Store.Forbidden;

        var slugTaken = await db.Stores
            .AnyAsync(s => s.Slug == request.Slug && s.Id != request.Id, cancellationToken);

        if (slugTaken)
            return DomainErrors.Store.SlugAlreadyExists;

        store.Update(
            request.Name,
            request.Description,
            request.Slug,
            request.PhoneNumber,
            request.Email,
            request.About);

        await db.SaveChangesAsync(cancellationToken);

        return Result.Updated;
    }
}
