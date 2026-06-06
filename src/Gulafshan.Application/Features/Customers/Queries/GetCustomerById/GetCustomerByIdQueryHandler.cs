using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Customers.Common;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Customers.Queries.GetCustomerById;

internal sealed class GetCustomerByIdQueryHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<GetCustomerByIdQuery, ErrorOr<CustomerResponse>>
{
    public async Task<ErrorOr<CustomerResponse>> Handle(
        GetCustomerByIdQuery request,
        CancellationToken cancellationToken)
    {
        var response = await db.Customers
            .AsNoTracking()
            .Where(c => c.Id == request.Id && !c.IsDeleted)
            .Select(c => new CustomerResponse(c.Id, c.UserId, c.FirstName, c.LastName, c.MiddleName, c.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken);

        if (response is null)
            return DomainErrors.Customer.NotFound;

        if (!workContext.IsAdmin && workContext.CustomerId != response.Id)
            return Error.Forbidden("Customer.Forbidden", "Bu amalni bajarishga ruxsat yo'q.");

        return response;
    }
}
