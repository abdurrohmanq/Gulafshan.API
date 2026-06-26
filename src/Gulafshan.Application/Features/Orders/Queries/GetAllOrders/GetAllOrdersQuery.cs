using ErrorOr;
using Gulafshan.Application.Features.Orders.Queries.Models;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.Application.Features.Orders.Queries.GetAllOrders;

/// <summary>
/// Barcha buyurtmalar (admin paneli) — holat (`Status equals`) va buyurtma raqami
/// (`OrderNumber contains`) generik filter orqali. Faqat admin.
/// </summary>
public sealed record GetAllOrdersQuery : FilteringRequest, IRequest<ErrorOr<PagedList<AdminOrderModel>>>;
