using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Orders.Queries.Models;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Errors;
using Gulafshan.Paging;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Orders.Queries.GetAllOrders;

internal sealed class GetAllOrdersQueryHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<GetAllOrdersQuery, ErrorOr<PagedList<AdminOrderModel>>>
{
    public async Task<ErrorOr<PagedList<AdminOrderModel>>> Handle(
        GetAllOrdersQuery request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        // Default tartib — eng yangi buyurtma birinchi (filter sort bermasa shu qoladi).
        var query = db.Orders
            .AsNoTracking()
            .OrderByDescending(o => o.PlacedAtUtc);

        var result = await query
            .ToPagedListAsync<Order, AdminOrderModel>(
                request,
                q => q.Select(o => new AdminOrderModel
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    CustomerName = o.Customer.FirstName + " " + o.Customer.LastName,
                    Status = o.Status,
                    PaymentStatus = o.PaymentStatus,
                    PaymentMethod = o.PaymentMethod,
                    Total = o.Total,
                    ItemCount = o.Items.Count,
                    PlacedAtUtc = o.PlacedAtUtc
                }));

        return result;
    }
}
