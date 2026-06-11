using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Payments.Queries.Models;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Payments.Queries.GetOrderPayments;

internal sealed class GetOrderPaymentsQueryHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    ICustomerContext customerContext)
    : IRequestHandler<GetOrderPaymentsQuery, ErrorOr<IReadOnlyList<PaymentModel>>>
{
    public async Task<ErrorOr<IReadOnlyList<PaymentModel>>> Handle(
        GetOrderPaymentsQuery request,
        CancellationToken cancellationToken)
    {
        var orderCustomerId = await db.Orders
            .Where(o => o.Id == request.OrderId)
            .Select(o => (Guid?)o.CustomerId)
            .FirstOrDefaultAsync(cancellationToken);

        if (orderCustomerId is null)
            return DomainErrors.Order.NotFound;

        // Faqat buyurtma egasi yoki admin to'lovlarni ko'ra oladi.
        if (!workContext.IsAdmin)
        {
            var customerId = await customerContext.GetCustomerIdAsync(cancellationToken);
            if (customerId != orderCustomerId)
                return DomainErrors.Order.Forbidden;
        }

        var payments = await db.Payments
            .AsNoTracking()
            .Where(p => p.OrderId == request.OrderId)
            .OrderBy(p => p.CreatedAtUtc)
            .Select(p => new PaymentModel
            {
                Id = p.Id,
                OrderId = p.OrderId,
                Type = p.Type,
                Method = p.Method,
                Amount = p.Amount,
                Status = p.Status,
                ExternalTransactionId = p.ExternalTransactionId,
                FailureReason = p.FailureReason,
                CreatedAtUtc = p.CreatedAtUtc,
                CompletedAtUtc = p.CompletedAtUtc
            })
            .ToListAsync(cancellationToken);

        return payments;
    }
}
