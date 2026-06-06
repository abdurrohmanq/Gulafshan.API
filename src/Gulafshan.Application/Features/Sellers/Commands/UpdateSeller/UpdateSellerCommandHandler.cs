using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Sellers.Common;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Sellers.Commands.UpdateSeller;

internal sealed class UpdateSellerCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<UpdateSellerCommand, ErrorOr<SellerResponse>>
{
    public async Task<ErrorOr<SellerResponse>> Handle(
        UpdateSellerCommand request,
        CancellationToken cancellationToken)
    {
        var seller = await db.Sellers
            .FirstOrDefaultAsync(s => s.Id == request.Id && !s.IsDeleted, cancellationToken);

        if (seller is null)
            return DomainErrors.Seller.NotFound;

        if (!workContext.IsAdmin && workContext.SellerId != seller.Id)
            return DomainErrors.Seller.Forbidden;

        seller.Update(
            request.FirstName, request.LastName, request.MiddleName,
            request.DateOfBirth, request.Gender,
            request.Phone, request.SecondaryPhone, request.TelegramUsername,
            request.PassportSeries, request.PassportNumber, request.Pinfl,
            request.BankName, request.BankCardNumber, request.BankCardHolderName);

        await db.SaveChangesAsync(cancellationToken);

        return new SellerResponse(seller.Id, seller.UserId, seller.FirstName, seller.LastName, seller.MiddleName,
            seller.Phone, seller.TelegramUsername, seller.AvatarUrl, seller.Status, seller.StoreId, seller.CreatedAt);
    }
}
