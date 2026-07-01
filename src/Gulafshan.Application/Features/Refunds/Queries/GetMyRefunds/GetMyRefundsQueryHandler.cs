using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Refunds.Queries.Models;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Refunds.Queries.GetMyRefunds;

internal sealed class GetMyRefundsQueryHandler(
    IApplicationDbContext db,
    ICustomerContext customerContext,
    IStorageService storage)
    : IRequestHandler<GetMyRefundsQuery, ErrorOr<IReadOnlyList<RefundModel>>>
{
    public async Task<ErrorOr<IReadOnlyList<RefundModel>>> Handle(
        GetMyRefundsQuery request,
        CancellationToken cancellationToken)
    {
        var customerId = await customerContext.GetCustomerIdAsync(cancellationToken);
        if (customerId is null)
            return DomainErrors.Auth.CustomerRequired;

        var rows = await db.RefundRequests
            .AsNoTracking()
            .Where(r => r.CustomerId == customerId.Value)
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
