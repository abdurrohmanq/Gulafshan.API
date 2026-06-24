using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Addresses.Commands.CreateAddress;

/// <summary>
/// Joriy mijoz uchun yetkazib berish manzili yaratadi. Koordinata ixtiyoriy
/// (xaritadan) — berilsa Location (Point) saqlanadi. Birinchi manzil avtomatik default.
/// </summary>
public sealed record CreateAddressCommand(
    string Label,
    Guid CityId,
    string District,
    string Street,
    string HouseNumber,
    string? Entrance,
    string? Floor,
    string? Flat,
    string? Doorphone,
    string? ReferencePoint,
    double? Latitude,
    double? Longitude,
    bool IsDefault) : IRequest<ErrorOr<Guid>>;
