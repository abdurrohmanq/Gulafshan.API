using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Cart.Commands.AddToCart;

public sealed record AddToCartCommand(
    Guid ProductVariantId,
    int Quantity) : IRequest<ErrorOr<Success>>;
