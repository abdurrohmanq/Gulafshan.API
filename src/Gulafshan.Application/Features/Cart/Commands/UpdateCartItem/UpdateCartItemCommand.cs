using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Cart.Commands.UpdateCartItem;

/// <summary>Savatdagi qatorning miqdorini mutlaq qiymatga o'rnatadi.</summary>
public sealed record UpdateCartItemCommand(
    Guid ProductVariantId,
    int Quantity) : IRequest<ErrorOr<Updated>>;
