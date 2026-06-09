using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Customers.Queries.Models;
using Gulafshan.Domain.Entities;
using Gulafshan.Paging;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Customers.Queries.GetCustomers;

internal sealed class GetCustomersQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetCustomersQuery, ErrorOr<PagedList<CustomerModel>>>
{
    public async Task<ErrorOr<PagedList<CustomerModel>>> Handle(
        GetCustomersQuery request,
        CancellationToken cancellationToken)
    {
        var result = await db.Customers
            .AsNoTracking()
            .ToPagedListAsync<Customer, CustomerModel>(
                request,
                q => q.Select(c => new CustomerModel
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    MiddleName = c.MiddleName,
                    AddressId = c.AddressId
                }));

        return result;
    }
}
