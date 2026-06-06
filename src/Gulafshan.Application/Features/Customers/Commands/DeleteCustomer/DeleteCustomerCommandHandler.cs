using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Customers.Commands.DeleteCustomer;

internal sealed class DeleteCustomerCommandHandler(IApplicationDbContext db)
    : IRequestHandler<DeleteCustomerCommand, ErrorOr<Deleted>>
{
    public async Task<ErrorOr<Deleted>> Handle(
        DeleteCustomerCommand request,
        CancellationToken cancellationToken)
    {
        var customer = await db.Customers
            .FirstOrDefaultAsync(c => c.Id == request.Id && !c.IsDeleted, cancellationToken);

        if (customer is null)
            return DomainErrors.Customer.NotFound;

        customer.IsDeleted = true;
        await db.SaveChangesAsync(cancellationToken);

        return Result.Deleted;
    }
}
