using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Customers.Commands.CreateCustomer;

internal sealed class CreateCustomerCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<CreateCustomerCommand, ErrorOr<Guid>>
{
    public async Task<ErrorOr<Guid>> Handle(
        CreateCustomerCommand request,
        CancellationToken cancellationToken)
    {
        var userId = workContext.UserId;

        var alreadyExists = await db.Customers
            .AnyAsync(c => c.UserId == userId, cancellationToken);

        if (alreadyExists)
            return DomainErrors.Customer.AlreadyExists;

        var customer = Customer.Create(userId, request.FirstName, request.LastName, request.MiddleName);

        db.Customers.Add(customer);
        await db.SaveChangesAsync(cancellationToken);

        return customer.Id;
    }
}
