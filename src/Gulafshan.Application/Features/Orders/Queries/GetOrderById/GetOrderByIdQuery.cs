using ErrorOr;
using Gulafshan.Application.Features.Orders.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.Orders.Queries.GetOrderById;

public sealed record GetOrderByIdQuery(Guid Id) : IRequest<ErrorOr<OrderDetailsModel>>;
