using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Orders.Queries.Models;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using Gulafshan.Paging;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Orders.Queries.GetStoreOrderItems;

internal sealed class GetStoreOrderItemsQueryHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<GetStoreOrderItemsQuery, ErrorOr<PagedList<StoreOrderItemModel>>>
{
    public async Task<ErrorOr<PagedList<StoreOrderItemModel>>> Handle(
        GetStoreOrderItemsQuery request,
        CancellationToken cancellationToken)
    {
        if (workContext.StoreId is null)
            return DomainErrors.Auth.SellerRequired;

        var storeId = workContext.StoreId.Value;

        // DBS: buyurtma oldindan to'lanadi — sellerga faqat TO'LANGAN buyurtmalar ko'rinadi
        // (to'lanmagan/"New" buyurtma sellerga bormaydi).
        return await db.OrderItems
            .AsNoTracking()
            .Where(i => i.StoreId == storeId && i.Order.PaymentStatus == PaymentStatus.Paid)
            .OrderByDescending(i => i.Order.PlacedAtUtc)
            .ToPagedListAsync<OrderItem, StoreOrderItemModel>(
                request,
                query => query.Select(i => new StoreOrderItemModel
                {
                    Id = i.Id,
                    OrderId = i.OrderId,
                    OrderNumber = i.Order.OrderNumber,
                    ProductName = i.ProductName,
                    VariantInfo = i.VariantInfo,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity,
                    TotalPrice = i.TotalPrice,
                    Status = i.Status,
                    TrackingNumber = i.TrackingNumber,
                    PlacedAtUtc = i.Order.PlacedAtUtc,
                    CityName = i.Order.ShippingAddress.City.Name,
                    District = i.Order.ShippingAddress.District
                }));
    }
}
