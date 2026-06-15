using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Sellers.Commands.RejectSeller;

/// <summary>Admin sotuvchi arizasini rad etadi: seller Rejected + do'kon faolsizlantiriladi.</summary>
internal sealed class RejectSellerCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<RejectSellerCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        RejectSellerCommand request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        var seller = await db.Sellers
            .FirstOrDefaultAsync(s => s.Id == request.SellerId, cancellationToken);

        if (seller is null)
            return DomainErrors.Seller.NotFound;

        seller.Reject(request.Reason);

        var store = await db.Stores
            .FirstOrDefaultAsync(s => s.Id == seller.StoreId, cancellationToken);
        store?.Deactivate();

        await db.SaveChangesAsync(cancellationToken);

        return Result.Updated;
    }
}
