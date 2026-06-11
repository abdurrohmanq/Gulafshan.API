using ErrorOr;
using Gulafshan.Domain.Enums;
using MediatR;

namespace Gulafshan.Application.Features.Orders.Commands.PlaceOrder;

/// <summary>Savatdagi mahsulotlardan buyurtma yaratadi (checkout).</summary>
public sealed record PlaceOrderCommand(
    Guid ShippingAddressId,
    PaymentMethod PaymentMethod,
    string? CustomerNote) : IRequest<ErrorOr<Guid>>;
