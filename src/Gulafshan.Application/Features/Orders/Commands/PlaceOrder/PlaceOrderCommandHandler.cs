using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Orders.Commands.PlaceOrder;

internal sealed class PlaceOrderCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    ICustomerContext customerContext)
    : IRequestHandler<PlaceOrderCommand, ErrorOr<Guid>>
{
    public async Task<ErrorOr<Guid>> Handle(
        PlaceOrderCommand request,
        CancellationToken cancellationToken)
    {
        var userId = workContext.UserId;
        if (userId == Guid.Empty)
            return DomainErrors.Auth.NotAuthenticated;

        // Buyurtma berish — bu Customer harakati. Profil checkout'dan oldin yaratilgan
        // bo'lishi kerak (frontend CreateCustomer chaqiradi); bu yerda DB'dan hal qilamiz.
        var customerId = await customerContext.GetCustomerIdAsync(cancellationToken);
        if (customerId is null)
            return DomainErrors.Customer.ProfileRequired;

        // Manzil mijozning o'ziniki ekanligini tekshiramiz.
        var addressBelongsToCustomer = await db.Addresses.AnyAsync(
            a => a.Id == request.ShippingAddressId
                 && a.OwnerId == customerId.Value
                 && a.OwnerType == AddressOwnerType.Customer,
            cancellationToken);

        if (!addressBelongsToCustomer)
            return DomainErrors.Order.InvalidShippingAddress;

        // Savat User-level — UserId bo'yicha yuklaymiz (variant + product bilan tracked,
        // stokni rezerv qilish va narx snapshot uchun).
        var cartItems = await db.CartItems
            .Where(c => c.UserId == userId)
            .Include(c => c.ProductVariant)
                .ThenInclude(v => v.Product)
            .ToListAsync(cancellationToken);

        if (cartItems.Count == 0)
            return DomainErrors.Cart.Empty;

        // Har bir variant hali ham sotuvda va yetarli stokda ekanligini tekshiramiz.
        foreach (var cartItem in cartItems)
        {
            var variant = cartItem.ProductVariant;
            if (!variant.IsActive)
                return DomainErrors.Variant.NotActive;
            if (variant.AvailableQuantity < cartItem.Quantity)
                return DomainErrors.Variant.InsufficientStock;
        }

        var order = Order.Create(
            customerId.Value,
            request.ShippingAddressId,
            GenerateOrderNumber(),
            request.CustomerNote);

        foreach (var cartItem in cartItems)
        {
            var variant = cartItem.ProductVariant;

            order.AddItem(
                variant.Id,
                variant.Product.StoreId,
                variant.Product.Name,
                BuildVariantInfo(variant),
                cartItem.Quantity,
                variant.Price);

            variant.Reserve(cartItem.Quantity);
            variant.Product.RecordSale(cartItem.Quantity);
        }

        var payment = Payment.CreatePayment(order.Id, request.PaymentMethod, order.Total);

        db.Orders.Add(order);
        db.Payments.Add(payment);
        db.CartItems.RemoveRange(cartItems);

        // Order + items + payment + stok rezervi + savatni tozalash — bitta tranzaksiya.
        // DBS: buyurtma oldindan to'lanadi — seller bildirishnomasi PlaceOrder'da EMAS,
        // to'lov tasdiqlangaнда (IPaymentConfirmationService.NotifyNewOrderAsync) yuboriladi.
        await db.SaveChangesAsync(cancellationToken);

        return order.Id;
    }

    private static string GenerateOrderNumber()
        => $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..23].ToUpperInvariant();

    private static string? BuildVariantInfo(ProductVariant variant)
    {
        var parts = new List<string>(3);
        if (!string.IsNullOrEmpty(variant.PotSize))
            parts.Add(variant.PotSize);
        if (variant.HeightCm.HasValue)
            parts.Add($"{variant.HeightCm} sm");
        if (variant.AgeMonths.HasValue)
            parts.Add($"{variant.AgeMonths} oylik");

        return parts.Count > 0 ? string.Join(", ", parts) : null;
    }
}
