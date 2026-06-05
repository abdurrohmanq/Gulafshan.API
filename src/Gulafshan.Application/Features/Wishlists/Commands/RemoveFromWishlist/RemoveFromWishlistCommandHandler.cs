using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Wishlists.Commands.RemoveFromWishlist;

internal sealed class RemoveFromWishlistCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<RemoveFromWishlistCommand, ErrorOr<Deleted>>
{
    public async Task<ErrorOr<Deleted>> Handle(
        RemoveFromWishlistCommand request,
        CancellationToken cancellationToken)
    {
        if (workContext.CustomerId is null)
            return Error.Forbidden("Auth.CustomerRequired", "Bu amal uchun customer huquqi talab qilinadi.");

        var customerId = workContext.CustomerId.Value;

        var item = await db.Wishlists
            .FirstOrDefaultAsync(
                w => w.CustomerId == customerId && w.ProductId == request.ProductId,
                cancellationToken);

        if (item is null)
            return DomainErrors.Wishlist.NotFound;

        db.Wishlists.Remove(item);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Deleted;
    }
}
