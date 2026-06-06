using ErrorOr;
using Gulafshan.Application.Features.Customers.Common;
using MediatR;

namespace Gulafshan.Application.Features.Customers.Commands.CreateCustomer;

public sealed record CreateCustomerCommand(
    Guid UserId,
    string FirstName,
    string LastName,
    string? MiddleName) : IRequest<ErrorOr<CustomerResponse>>;
