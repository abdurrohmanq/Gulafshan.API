using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Orders.Queries.Models;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Orders.Queries.GetOrderById;

internal sealed class GetOrderByIdQueryHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    ICustomerContext customerContext)
    : IRequestHandler<GetOrderByIdQuery, ErrorOr<OrderDetailsModel>>
{
    public async Task<ErrorOr<OrderDetailsModel>> Handle(
        GetOrderByIdQuery request,
        CancellationToken cancellationToken)
    {
        var order = await db.Orders
            .AsNoTracking()
            .Where(o => o.Id == request.Id)
            .Select(o => new
            {
                o.CustomerId,
                Model = new OrderDetailsModel
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    Status = o.Status,
                    PaymentStatus = o.PaymentStatus,
                    PaymentMethod = o.PaymentMethod,
                    Subtotal = o.Subtotal,
                    DiscountAmount = o.DiscountAmount,
                    DeliveryFee = o.DeliveryFee,
                    Total = o.Total,
                    CustomerNote = o.CustomerNote,
                    PlacedAtUtc = o.PlacedAtUtc,
                    CompletedAtUtc = o.CompletedAtUtc,
                    CancelledAtUtc = o.CancelledAtUtc,
                    CityName = o.ShippingAddress.City.Name,
                    District = o.ShippingAddress.District,
                    Street = o.ShippingAddress.Street,
                    HouseNumber = o.ShippingAddress.HouseNumber,
                    Items = o.Items
                        .Select(i => new OrderItemModel
                        {
                            Id = i.Id,
                            VariantId = i.VariantId,
                            ProductId = i.Variant.ProductId,
                            ProductName = i.ProductName,
                            VariantInfo = i.VariantInfo,
                            ThumbnailUrl = i.Variant.Product.Media
                                .Where(m => m.IsPrimary)
                                .Select(m => m.ThumbnailUrl)
                                .FirstOrDefault(),
                            StoreId = i.StoreId,
                            StoreName = i.Store.Name,
                            UnitPrice = i.UnitPrice,
                            Quantity = i.Quantity,
                            TotalPrice = i.TotalPrice,
                            Status = i.Status,
                            TrackingNumber = i.TrackingNumber,
                            HasReview = db.Reviews.Any(r => r.OrderItemId == i.Id)
                        })
                        .ToList()
                }
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (order is null)
            return DomainErrors.Order.NotFound;

        // Faqat buyurtma egasi yoki admin ko'ra oladi.
        if (!workContext.IsAdmin)
        {
            var customerId = await customerContext.GetCustomerIdAsync(cancellationToken);
            if (customerId != order.CustomerId)
                return DomainErrors.Order.Forbidden;
        }

        return order.Model;
    }
}
