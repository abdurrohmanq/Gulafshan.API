using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Cart.Commands.ClearCart;

public sealed record ClearCartCommand : IRequest<ErrorOr<Deleted>>;
