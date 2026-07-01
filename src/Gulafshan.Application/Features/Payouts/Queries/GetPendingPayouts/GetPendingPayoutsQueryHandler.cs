using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Payouts.Queries.GetPendingPayouts;

internal sealed class GetPendingPayoutsQueryHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<GetPendingPayoutsQuery, ErrorOr<IReadOnlyList<PendingPayoutModel>>>
{
    public async Task<ErrorOr<IReadOnlyList<PendingPayoutModel>>> Handle(
        GetPendingPayoutsQuery request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        var groups = await db.SellerEarnings
            .AsNoTracking()
            .Where(e => e.Status == EarningStatus.Available)
            .GroupBy(e => e.SellerId)
            .Select(g => new { SellerId = g.Key, Amount = g.Sum(e => e.NetAmount), Count = g.Count() })
            .ToListAsync(cancellationToken);

        if (groups.Count == 0)
            return new List<PendingPayoutModel>();

        var sellerIds = groups.Select(g => g.SellerId).ToList();
        var sellers = await db.Sellers
            .AsNoTracking()
            .Where(s => sellerIds.Contains(s.Id))
            .Select(s => new { s.Id, s.FirstName, s.LastName, StoreName = s.Store.Name })
            .ToDictionaryAsync(s => s.Id, cancellationToken);

        IReadOnlyList<PendingPayoutModel> result = groups
            .Select(g =>
            {
                sellers.TryGetValue(g.SellerId, out var seller);
                return new PendingPayoutModel
                {
                    SellerId = g.SellerId,
                    SellerName = seller is null ? string.Empty : $"{seller.FirstName} {seller.LastName}".Trim(),
                    StoreName = seller?.StoreName ?? string.Empty,
                    AvailableAmount = g.Amount,
                    EarningCount = g.Count
                };
            })
            .OrderByDescending(p => p.AvailableAmount)
            .ToList();

        return result.ToErrorOr();
    }
}
