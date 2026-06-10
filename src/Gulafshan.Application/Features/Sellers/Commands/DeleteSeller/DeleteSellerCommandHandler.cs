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
        // Single round trip: UPDATE returns 0 if not found (global filter excludes already-deleted rows).
        var affected = await db.Sellers
            .Where(s => s.Id == request.Id)
            .ExecuteUpdateAsync(
                calls => calls.SetProperty(s => s.IsDeleted, true),
                cancellationToken);

        return affected == 0
            ? DomainErrors.Seller.NotFound
            : Result.Deleted;
    }
}
