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
        // Single round trip: UPDATE returns 0 if not found (global filter excludes already-deleted rows).
        var affected = await db.Customers
            .Where(c => c.Id == request.Id)
            .ExecuteUpdateAsync(
                calls => calls.SetProperty(c => c.IsDeleted, true),
                cancellationToken);

        return affected == 0
            ? DomainErrors.Customer.NotFound
            : Result.Deleted;
    }
}
