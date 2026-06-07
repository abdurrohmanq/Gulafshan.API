using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Customers.Queries.Models;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Customers.Queries.GetCustomerById;

internal sealed class GetCustomerByIdQueryHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<GetCustomerByIdQuery, ErrorOr<CustomerModel>>
{
    public async Task<ErrorOr<CustomerModel>> Handle(
        GetCustomerByIdQuery request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin && workContext.CustomerId != request.Id)
            return Error.Forbidden("Customer.Forbidden", "Bu amalni bajarishga ruxsat yo'q.");

        var response = await db.Customers
            .AsNoTracking()
            .Where(c => c.Id == request.Id)
            .Select(c => new CustomerModel
            {
                Id = c.Id,
                UserId = c.UserId,
                FirstName = c.FirstName,
                LastName = c.LastName,
                MiddleName = c.MiddleName,
                AddressId = c.AddressId
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (response is null)
            return DomainErrors.Customer.NotFound;

        return response;
    }
}
