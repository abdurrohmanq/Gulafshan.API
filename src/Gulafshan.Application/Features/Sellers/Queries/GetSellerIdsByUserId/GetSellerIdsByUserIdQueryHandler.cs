using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Sellers.Queries.GetSellerIdsByUserId;

/// <summary>
/// Identity token uchun sotuvchi ids'lari. Faqat <b>Active</b> (admin tasdiqlagan)
/// sotuvchi qaytariladi — Pending/Rejected/Draft holatda "topilmadi" (token "Seller" rolisiz).
/// </summary>
internal sealed class GetSellerIdsByUserIdQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetSellerIdsByUserIdQuery, ErrorOr<(Guid SellerId, Guid StoreId)>>
{
    public async Task<ErrorOr<(Guid SellerId, Guid StoreId)>> Handle(
        GetSellerIdsByUserIdQuery request,
        CancellationToken cancellationToken)
    {
        var result = await db.Sellers
            .AsNoTracking()
            .Where(s => s.UserId == request.UserId && s.Status == SellerStatus.Active)
            .Select(s => new { s.Id, s.StoreId })
            .FirstOrDefaultAsync(cancellationToken);

        if (result is null)
            return DomainErrors.Seller.NotFound;

        return (result.Id, result.StoreId);
    }
}
