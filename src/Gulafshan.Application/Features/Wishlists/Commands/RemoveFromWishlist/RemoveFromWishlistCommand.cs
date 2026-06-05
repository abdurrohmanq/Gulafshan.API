using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Wishlists.Commands.RemoveFromWishlist;

public sealed record RemoveFromWishlistCommand(Guid ProductId) : IRequest<ErrorOr<Deleted>>;
