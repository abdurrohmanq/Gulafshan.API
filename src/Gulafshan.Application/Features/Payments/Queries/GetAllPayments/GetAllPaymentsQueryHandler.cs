using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Payments.Queries.Models;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Errors;
using Gulafshan.Paging;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Payments.Queries.GetAllPayments;

internal sealed class GetAllPaymentsQueryHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<GetAllPaymentsQuery, ErrorOr<PagedList<AdminPaymentModel>>>
{
    public async Task<ErrorOr<PagedList<AdminPaymentModel>>> Handle(
        GetAllPaymentsQuery request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        var query = db.Payments
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAtUtc);

        var result = await query
            .ToPagedListAsync<Payment, AdminPaymentModel>(
                request,
                q => q.Select(p => new AdminPaymentModel
                {
                    Id = p.Id,
                    OrderId = p.OrderId,
                    OrderNumber = p.Order.OrderNumber,
                    CustomerName = p.Order.Customer.FirstName + " " + p.Order.Customer.LastName,
                    Type = p.Type,
                    Method = p.Method,
                    Amount = p.Amount,
                    Status = p.Status,
                    ExternalTransactionId = p.ExternalTransactionId,
                    CreatedAtUtc = p.CreatedAtUtc,
                    CompletedAtUtc = p.CompletedAtUtc
                }));

        return result;
    }
}
