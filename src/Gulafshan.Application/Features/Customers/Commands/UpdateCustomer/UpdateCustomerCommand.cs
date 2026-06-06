using ErrorOr;
using Gulafshan.Application.Features.Customers.Common;
using MediatR;

namespace Gulafshan.Application.Features.Customers.Commands.UpdateCustomer;

public sealed record UpdateCustomerCommand(
    Guid Id,
    string FirstName,
    string LastName,
    string? MiddleName) : IRequest<ErrorOr<CustomerResponse>>;
