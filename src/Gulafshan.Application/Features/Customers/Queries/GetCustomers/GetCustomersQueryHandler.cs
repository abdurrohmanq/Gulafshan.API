using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Common.Models;
using Gulafshan.Application.Features.Customers.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Customers.Queries.GetCustomers;

internal sealed class GetCustomersQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetCustomersQuery, ErrorOr<PagedResult<CustomerResponse>>>
{
    public async Task<ErrorOr<PagedResult<CustomerResponse>>> Handle(
        GetCustomersQuery request,
        CancellationToken cancellationToken)
    {
        var query = db.Customers
            .AsNoTracking()
            .Where(c => !c.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.ToLower();
            query = query.Where(c =>
                c.FirstName.ToLower().Contains(search) ||
                c.LastName.ToLower().Contains(search));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(c => new CustomerResponse(c.Id, c.UserId, c.FirstName, c.LastName, c.MiddleName, c.CreatedAt))
            .ToListAsync(cancellationToken);

        return new PagedResult<CustomerResponse>(items, totalCount, request.PageNumber, request.PageSize);
    }
}
