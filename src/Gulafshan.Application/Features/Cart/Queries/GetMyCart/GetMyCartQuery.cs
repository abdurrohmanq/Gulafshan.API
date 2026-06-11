using ErrorOr;
using Gulafshan.Application.Features.Cart.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.Cart.Queries.GetMyCart;

/// <summary>Joriy mijozning savatini oladi.</summary>
public sealed record GetMyCartQuery : IRequest<ErrorOr<CartModel>>;
