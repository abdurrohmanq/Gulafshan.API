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
        if (!workContext.IsAuthenticated)
            return Error.Forbidden("Auth.Required", "Bu amal uchun tizimga kirish talab qilinadi.");

        var userId = workContext.UserId;

        var item = await db.Wishlists
            .FirstOrDefaultAsync(
                w => w.UserId == userId && w.ProductId == request.ProductId,
                cancellationToken);

        if (item is null)
            return DomainErrors.Wishlist.NotFound;

        db.Wishlists.Remove(item);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Deleted;
    }
}
