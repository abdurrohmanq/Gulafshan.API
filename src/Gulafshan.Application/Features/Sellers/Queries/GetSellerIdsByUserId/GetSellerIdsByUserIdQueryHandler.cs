using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Sellers.Queries.GetSellerIdsByUserId;

internal sealed class GetSellerIdsByUserIdQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetSellerIdsByUserIdQuery, ErrorOr<(Guid SellerId, Guid StoreId)>>
{
    public async Task<ErrorOr<(Guid SellerId, Guid StoreId)>> Handle(
        GetSellerIdsByUserIdQuery request,
        CancellationToken cancellationToken)
    {
        var result = await db.Sellers
            .AsNoTracking()
            .Where(s => s.UserId == request.UserId)
            .Select(s => new { s.Id, s.StoreId })
            .FirstOrDefaultAsync(cancellationToken);

        if (result is null)
            return DomainErrors.Seller.NotFound;

        return (result.Id, result.StoreId);
    }
}
