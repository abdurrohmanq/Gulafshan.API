using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Wishlists.Commands.AddToWishlist;

public sealed record AddToWishlistCommand(Guid ProductId) : IRequest<ErrorOr<Success>>;
