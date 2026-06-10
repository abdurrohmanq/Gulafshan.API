using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Customers.Commands.CreateCustomer;

public sealed record CreateCustomerCommand(
    string FirstName,
    string LastName,
    string? MiddleName) : IRequest<ErrorOr<Guid>>;
