using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Customers.Commands.DeleteCustomer;

public sealed record DeleteCustomerCommand(Guid Id) : IRequest<ErrorOr<Deleted>>;
