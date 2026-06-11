using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Orders.Queries.Models;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Errors;
using Gulafshan.Paging;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Orders.Queries.GetMyOrders;

internal sealed class GetMyOrdersQueryHandler(
    IApplicationDbContext db,
    ICustomerContext customerContext)
    : IRequestHandler<GetMyOrdersQuery, ErrorOr<PagedList<OrderSummaryModel>>>
{
    public async Task<ErrorOr<PagedList<OrderSummaryModel>>> Handle(
        GetMyOrdersQuery request,
        CancellationToken cancellationToken)
    {
        var customerId = await customerContext.GetCustomerIdAsync(cancellationToken);

        // Customer profili hali yo'q bo'lsa — buyurtmalar ham yo'q.
        if (customerId is null)
            return PagedList.Create(new List<OrderSummaryModel>(), 0);

        return await db.Orders
            .AsNoTracking()
            .Where(o => o.CustomerId == customerId.Value)
            .OrderByDescending(o => o.PlacedAtUtc)
            .ToPagedListAsync<Order, OrderSummaryModel>(
                request,
                query => query.Select(o => new OrderSummaryModel
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    Status = o.Status,
                    PaymentStatus = o.PaymentStatus,
                    Total = o.Total,
                    ItemCount = o.Items.Count,
                    PlacedAtUtc = o.PlacedAtUtc,
                    ThumbnailUrl = o.Items
                        .Select(i => i.Variant.Product.Media
                            .Where(m => m.IsPrimary)
                            .Select(m => m.ThumbnailUrl)
                            .FirstOrDefault())
                        .FirstOrDefault()
                }));
    }
}
