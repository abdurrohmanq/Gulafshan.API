using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Customers.Queries.Models;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Errors;
using Gulafshan.Paging;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Customers.Queries.GetAllCustomers;

internal sealed class GetAllCustomersQueryHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<GetAllCustomersQuery, ErrorOr<PagedList<AdminCustomerModel>>>
{
    public async Task<ErrorOr<PagedList<AdminCustomerModel>>> Handle(
        GetAllCustomersQuery request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        var query = db.Customers
            .AsNoTracking()
            .OrderByDescending(c => c.CreatedAt);

        var result = await query
            .ToPagedListAsync<Customer, AdminCustomerModel>(
                request,
                q => q.Select(c => new AdminCustomerModel
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    MiddleName = c.MiddleName,
                    OrderCount = db.Orders.Count(o => o.CustomerId == c.Id),
                    CreatedAt = c.CreatedAt
                }));

        return result;
    }
}
