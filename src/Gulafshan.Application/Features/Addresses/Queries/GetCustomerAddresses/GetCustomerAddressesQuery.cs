using ErrorOr;
using Gulafshan.Application.Features.Addresses.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.Addresses.Queries.GetCustomerAddresses;

/// <summary>
/// Joriy mijozning barcha manzillari (default birinchi). Profil yo'q bo'lsa bo'sh ro'yxat.
/// </summary>
public sealed record GetCustomerAddressesQuery : IRequest<ErrorOr<IReadOnlyList<AddressModel>>>;
