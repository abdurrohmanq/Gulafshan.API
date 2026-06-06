using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Customers.Common;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Customers.Commands.UpdateCustomer;

internal sealed class UpdateCustomerCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<UpdateCustomerCommand, ErrorOr<CustomerResponse>>
{
    public async Task<ErrorOr<CustomerResponse>> Handle(
        UpdateCustomerCommand request,
        CancellationToken cancellationToken)
    {
        var customer = await db.Customers
            .FirstOrDefaultAsync(c => c.Id == request.Id && !c.IsDeleted, cancellationToken);

        if (customer is null)
            return DomainErrors.Customer.NotFound;

        if (!workContext.IsAdmin && workContext.CustomerId != customer.Id)
            return Error.Forbidden("Customer.Forbidden", "Bu amalni bajarishga ruxsat yo'q.");

        customer.Update(request.FirstName, request.LastName, request.MiddleName);
        await db.SaveChangesAsync(cancellationToken);

        return new CustomerResponse(customer.Id, customer.UserId, customer.FirstName, customer.LastName, customer.MiddleName, customer.CreatedAt);
    }
}
