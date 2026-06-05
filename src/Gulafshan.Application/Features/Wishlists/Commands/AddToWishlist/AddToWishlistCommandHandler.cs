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
    : IRequestHandler<AddToWishlistCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(
        AddToWishlistCommand request,
        CancellationToken cancellationToken)
    {
        if (workContext.CustomerId is null)
            return Error.Forbidden("Auth.CustomerRequired", "Bu amal uchun customer huquqi talab qilinadi.");

        var customerId = workContext.CustomerId.Value;

        var alreadyExists = await db.Wishlists
            .AnyAsync(w => w.CustomerId == customerId && w.ProductId == request.ProductId, cancellationToken);

        if (alreadyExists)
            return DomainErrors.Wishlist.AlreadyExists;

        var productExists = await db.Products
            .AnyAsync(p => p.Id == request.ProductId, cancellationToken);

        if (!productExists)
            return DomainErrors.Product.NotFound;

        var wishlist = Wishlist.Create(customerId, request.ProductId);
        db.Wishlists.Add(wishlist);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }
}
