using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Cart.Commands.RemoveFromCart;

public sealed record RemoveFromCartCommand(Guid ProductVariantId) : IRequest<ErrorOr<Deleted>>;
