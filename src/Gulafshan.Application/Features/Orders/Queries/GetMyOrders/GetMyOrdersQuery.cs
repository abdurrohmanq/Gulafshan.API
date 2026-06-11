using ErrorOr;
using Gulafshan.Application.Features.Orders.Queries.Models;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.Application.Features.Orders.Queries.GetMyOrders;

public sealed record GetMyOrdersQuery : FilteringRequest, IRequest<ErrorOr<PagedList<OrderSummaryModel>>>;
