using ErrorOr;
using Gulafshan.Application.Features.Customers.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.Customers.Queries.GetMyAddresses;

/// <summary>
/// Joriy mijozning yetkazib berish manzillari. Profil hali yo'q bo'lsa bo'sh ro'yxat
/// (xato emas) — checkout shu holatda manzil formasini ko'rsatadi.
/// </summary>
public sealed record GetMyAddressesQuery : IRequest<ErrorOr<IReadOnlyList<AddressModel>>>;
