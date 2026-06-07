using ErrorOr;
using Gulafshan.Application.Features.Customers.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.Customers.Queries.GetCustomerById;

public sealed record GetCustomerByIdQuery(Guid Id) : IRequest<ErrorOr<CustomerModel>>;
