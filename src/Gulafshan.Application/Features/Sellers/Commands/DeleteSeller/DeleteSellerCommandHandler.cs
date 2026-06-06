using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Sellers.Commands.DeleteSeller;

internal sealed class DeleteSellerCommandHandler(IApplicationDbContext db)
    : IRequestHandler<DeleteSellerCommand, ErrorOr<Deleted>>
{
    public async Task<ErrorOr<Deleted>> Handle(
        DeleteSellerCommand request,
        CancellationToken cancellationToken)
    {
        var seller = await db.Sellers
            .FirstOrDefaultAsync(s => s.Id == request.Id && !s.IsDeleted, cancellationToken);

        if (seller is null)
            return DomainErrors.Seller.NotFound;

        seller.IsDeleted = true;
        await db.SaveChangesAsync(cancellationToken);

        return Result.Deleted;
    }
}
