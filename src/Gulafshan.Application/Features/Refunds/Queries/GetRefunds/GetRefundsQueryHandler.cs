using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Refunds.Queries.Models;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Refunds.Queries.GetRefunds;

internal sealed class GetRefundsQueryHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    IStorageService storage)
    : IRequestHandler<GetRefundsQuery, ErrorOr<IReadOnlyList<RefundModel>>>
{
    public async Task<ErrorOr<IReadOnlyList<RefundModel>>> Handle(
        GetRefundsQuery request,
        CancellationToken cancellationToken)
    {
        IQueryable<RefundRequest> query = db.RefundRequests.AsNoTracking();

        if (!workContext.IsAdmin)
        {
            if (workContext.SellerId is not { } sellerId)
                return DomainErrors.Auth.SellerRequired;
            query = query.Where(r => r.SellerId == sellerId);
        }

        if (request.Status is { } status)
            query = query.Where(r => r.Status == (RefundStatus)status);

        var rows = await query
            .OrderByDescending(r => r.CreatedAtUtc)
            .Select(r => new RefundRow
            {
                Id = r.Id,
                OrderItemId = r.OrderItemId,
                ProductName = r.OrderItem.ProductName,
                Reason = r.Reason,
                Description = r.Description,
                RequestedAmount = r.RequestedAmount,
                Status = r.Status,
                ReviewerNote = r.ReviewerNote,
                MediaPaths = r.Media.Select(m => m.Url).ToList(),
                CreatedAtUtc = r.CreatedAtUtc,
                ReviewedAtUtc = r.ReviewedAtUtc
            })
            .ToListAsync(cancellationToken);

        return rows.ToRefundModels(storage).ToErrorOr();
    }
}
