using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Customers.Common;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Customers.Commands.CreateCustomer;

internal sealed class CreateCustomerCommandHandler(IApplicationDbContext db)
    : IRequestHandler<CreateCustomerCommand, ErrorOr<CustomerResponse>>
{
    public async Task<ErrorOr<CustomerResponse>> Handle(
        CreateCustomerCommand request,
        CancellationToken cancellationToken)
    {
        var alreadyExists = await db.Customers
            .AnyAsync(c => c.UserId == request.UserId && !c.IsDeleted, cancellationToken);

        if (alreadyExists)
            return DomainErrors.Customer.AlreadyExists;

        var customer = Customer.Create(request.UserId, request.FirstName, request.LastName, request.MiddleName);

        db.Customers.Add(customer);
        await db.SaveChangesAsync(cancellationToken);

        return new CustomerResponse(customer.Id, customer.UserId, customer.FirstName, customer.LastName, customer.MiddleName, customer.CreatedAt);
    }
}
