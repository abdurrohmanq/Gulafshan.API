using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Orders.Commands.CancelOrder;

public sealed record CancelOrderCommand(Guid Id) : IRequest<ErrorOr<Updated>>;
