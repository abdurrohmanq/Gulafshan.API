using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Sellers.Commands.CreateSeller;

internal sealed class CreateSellerCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<CreateSellerCommand, ErrorOr<Guid>>
{
    public async Task<ErrorOr<Guid>> Handle(
        CreateSellerCommand request,
        CancellationToken cancellationToken)
    {
        var userId = workContext.UserId;

        var alreadyExists = await db.Sellers
            .AnyAsync(s => s.UserId == userId, cancellationToken);

        if (alreadyExists)
            return DomainErrors.Seller.AlreadyExists;

        var storeExists = await db.Stores
            .AnyAsync(s => s.Id == request.StoreId, cancellationToken);

        if (!storeExists)
            return DomainErrors.Store.NotFound;

        var seller = Seller.Create(
            userId,
            request.FirstName,
            request.LastName,
            request.MiddleName,
            request.Phone,
            request.StoreId);

        db.Sellers.Add(seller);
        await db.SaveChangesAsync(cancellationToken);

        return seller.Id;
    }
}
