using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Customers.Commands.UpdateCustomer;

internal sealed class UpdateCustomerCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<UpdateCustomerCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        UpdateCustomerCommand request,
        CancellationToken cancellationToken)
    {
        var customer = await db.Customers
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (customer is null)
            return DomainErrors.Customer.NotFound;

        if (!workContext.IsAdmin && workContext.CustomerId != customer.Id)
            return Error.Forbidden("Customer.Forbidden", "Bu amalni bajarishga ruxsat yo'q.");

        customer.Update(request.FirstName, request.LastName, request.MiddleName);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Updated;
    }
}
