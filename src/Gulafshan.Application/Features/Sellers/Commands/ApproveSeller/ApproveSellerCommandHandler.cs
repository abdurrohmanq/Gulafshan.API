using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Sellers.Commands.ApproveSeller;

/// <summary>Admin sotuvchini tasdiqlaydi: seller Active + do'kon faollashtiriladi.</summary>
internal sealed class ApproveSellerCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<ApproveSellerCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        ApproveSellerCommand request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        var seller = await db.Sellers
            .FirstOrDefaultAsync(s => s.Id == request.SellerId, cancellationToken);

        if (seller is null)
            return DomainErrors.Seller.NotFound;

        var store = await db.Stores
            .FirstOrDefaultAsync(s => s.Id == seller.StoreId, cancellationToken);

        if (store is null)
            return DomainErrors.Store.NotFound;

        seller.Approve();
        store.Activate();

        await db.SaveChangesAsync(cancellationToken);

        return Result.Updated;
    }
}
