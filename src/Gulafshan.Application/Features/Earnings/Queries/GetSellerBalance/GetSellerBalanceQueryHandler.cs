using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Earnings.Queries.GetSellerBalance;

internal sealed class GetSellerBalanceQueryHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<GetSellerBalanceQuery, ErrorOr<SellerBalanceModel>>
{
    public async Task<ErrorOr<SellerBalanceModel>> Handle(
        GetSellerBalanceQuery request,
        CancellationToken cancellationToken)
    {
        if (workContext.SellerId is not { } sellerId)
            return DomainErrors.Auth.SellerRequired;

        var totals = await db.SellerEarnings
            .AsNoTracking()
            .Where(e => e.SellerId == sellerId)
            .GroupBy(e => e.Status)
            .Select(g => new { Status = g.Key, Total = g.Sum(e => e.NetAmount) })
            .ToListAsync(cancellationToken);

        decimal Sum(EarningStatus status) => totals.FirstOrDefault(t => t.Status == status)?.Total ?? 0m;

        return new SellerBalanceModel
        {
            Held = Sum(EarningStatus.Held),
            Available = Sum(EarningStatus.Available),
            PaidOut = Sum(EarningStatus.PaidOut)
        };
    }
}
