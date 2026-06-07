using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Customers.Queries.GetCustomerIdByUserId;

public sealed record GetCustomerIdByUserIdQuery(Guid UserId) : IRequest<ErrorOr<Guid>>;
