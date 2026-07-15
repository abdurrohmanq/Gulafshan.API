using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Wishlists.Commands.AddToWishlist;

internal sealed class AddToWishlistCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<AddToWishlistCommand, ErrorOr<Created>>
{
    public async Task<ErrorOr<Created>> Handle(
        AddToWishlistCommand request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAuthenticated)
            return Error.Forbidden("Auth.Required", "Bu amal uchun tizimga kirish talab qilinadi.");

        var userId = workContext.UserId;

        var alreadyExists = await db.Wishlists
            .AnyAsync(w => w.UserId == userId && w.ProductId == request.ProductId, cancellationToken);

        if (alreadyExists)
            return DomainErrors.Wishlist.AlreadyExists;

        var productExists = await db.Products
            .AnyAsync(p => p.Id == request.ProductId, cancellationToken);

        if (!productExists)
            return DomainErrors.Product.NotFound;

        var wishlist = Wishlist.Create(userId, request.ProductId);
        db.Wishlists.Add(wishlist);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Created;
    }
}
