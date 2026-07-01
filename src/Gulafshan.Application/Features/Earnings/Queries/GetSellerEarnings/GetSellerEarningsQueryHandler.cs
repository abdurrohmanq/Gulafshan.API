using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Earnings.Queries.GetSellerEarnings;

internal sealed class GetSellerEarningsQueryHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<GetSellerEarningsQuery, ErrorOr<IReadOnlyList<SellerEarningModel>>>
{
    public async Task<ErrorOr<IReadOnlyList<SellerEarningModel>>> Handle(
        GetSellerEarningsQuery request,
        CancellationToken cancellationToken)
    {
        if (workContext.SellerId is not { } sellerId)
            return DomainErrors.Auth.SellerRequired;

        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 100 ? 20 : request.PageSize;

        var rows = await db.SellerEarnings
            .AsNoTracking()
            .Where(e => e.SellerId == sellerId)
            .OrderByDescending(e => e.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new
            {
                e.Id,
                e.OrderItemId,
                e.OrderItem.ProductName,
                e.GrossAmount,
                e.CommissionAmount,
                e.NetAmount,
                e.Status,
                e.AvailableAtUtc,
                e.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);

        IReadOnlyList<SellerEarningModel> result = rows
            .Select(e => new SellerEarningModel
            {
                Id = e.Id,
                OrderItemId = e.OrderItemId,
                ProductName = e.ProductName,
                GrossAmount = e.GrossAmount,
                CommissionAmount = e.CommissionAmount,
                NetAmount = e.NetAmount,
                Status = e.Status.ToString(),
                AvailableAtUtc = e.AvailableAtUtc,
                CreatedAtUtc = e.CreatedAtUtc
            })
            .ToList();

        return result.ToErrorOr();
    }
}
