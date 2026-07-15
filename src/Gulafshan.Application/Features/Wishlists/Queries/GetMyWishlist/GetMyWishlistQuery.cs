using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Wishlists.Queries.GetMyWishlist;

/// <summary>Joriy mijozning sevimlilar ro'yxatidagi mahsulot Id'lari (yangi qo'shilgani birinchi).</summary>
public sealed record GetMyWishlistQuery : IRequest<ErrorOr<IReadOnlyList<Guid>>>;
