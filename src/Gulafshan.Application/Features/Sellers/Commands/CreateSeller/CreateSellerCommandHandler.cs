using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Sellers.Common;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Sellers.Commands.CreateSeller;

internal sealed class CreateSellerCommandHandler(IApplicationDbContext db)
    : IRequestHandler<CreateSellerCommand, ErrorOr<SellerResponse>>
{
    public async Task<ErrorOr<SellerResponse>> Handle(
        CreateSellerCommand request,
        CancellationToken cancellationToken)
    {
        var alreadyExists = await db.Sellers
            .AnyAsync(s => s.UserId == request.UserId && !s.IsDeleted, cancellationToken);

        if (alreadyExists)
            return DomainErrors.Seller.AlreadyExists;

        var storeExists = await db.Stores
            .AnyAsync(s => s.Id == request.StoreId, cancellationToken);

        if (!storeExists)
            return DomainErrors.Store.NotFound;

        var seller = Seller.Create(
            request.UserId,
            request.FirstName,
            request.LastName,
            request.MiddleName,
            request.Phone,
            request.StoreId);

        db.Sellers.Add(seller);
        await db.SaveChangesAsync(cancellationToken);

        return ToResponse(seller);
    }

    private static SellerResponse ToResponse(Seller seller)
        => new(seller.Id, seller.UserId, seller.FirstName, seller.LastName, seller.MiddleName,
               seller.Phone, seller.TelegramUsername, seller.AvatarUrl, seller.Status, seller.StoreId, seller.CreatedAt);
}
