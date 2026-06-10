using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Stores.Commands.DeleteStore;

internal sealed class DeleteStoreCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<DeleteStoreCommand, ErrorOr<Deleted>>
{
    public async Task<ErrorOr<Deleted>> Handle(
        DeleteStoreCommand request,
        CancellationToken cancellationToken)
    {
        // Single round trip: existence + HasSellers via scalar subquery.
        // store.Id == request.Id is guaranteed (loaded by PK), so ownership
        // check uses request.Id directly — no entity columns needed.
        var checks = await db.Stores
            .Where(s => s.Id == request.Id)
            .Select(s => new
            {
                HasSellers = db.Sellers.Any(sl => sl.StoreId == s.Id)
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (checks is null)
            return DomainErrors.Store.NotFound;

        if (!workContext.IsAdmin && workContext.StoreId != request.Id)
            return DomainErrors.Store.Forbidden;

        if (checks.HasSellers)
            return DomainErrors.Store.HasSellers;

        await db.Stores
            .Where(s => s.Id == request.Id)
            .ExecuteUpdateAsync(
                calls => calls.SetProperty(s => s.IsDeleted, true),
                cancellationToken);

        return Result.Deleted;
    }
}
