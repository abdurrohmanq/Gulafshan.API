using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Common.Models;
using Gulafshan.Application.Features.Sellers.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Sellers.Queries.GetSellers;

internal sealed class GetSellersQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetSellersQuery, ErrorOr<PagedResult<SellerResponse>>>
{
    public async Task<ErrorOr<PagedResult<SellerResponse>>> Handle(
        GetSellersQuery request,
        CancellationToken cancellationToken)
    {
        var query = db.Sellers
            .AsNoTracking()
            .Where(s => !s.IsDeleted);

        if (request.Status.HasValue)
            query = query.Where(s => s.Status == request.Status.Value);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.ToLower();
            query = query.Where(s =>
                s.FirstName.ToLower().Contains(search) ||
                s.LastName.ToLower().Contains(search) ||
                s.Phone.Contains(search));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.FirstName)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(s => new SellerResponse(
                s.Id, s.UserId, s.FirstName, s.LastName, s.MiddleName,
                s.Phone, s.TelegramUsername, s.AvatarUrl, s.Status, s.StoreId, s.CreatedAt))
            .ToListAsync(cancellationToken);

        return new PagedResult<SellerResponse>(items, totalCount, request.PageNumber, request.PageSize);
    }
}
