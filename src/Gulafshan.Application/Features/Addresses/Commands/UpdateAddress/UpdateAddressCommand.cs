using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Addresses.Commands.UpdateAddress;

/// <summary>Mavjud manzilni tahrirlaydi (koordinata bilan yoki koordinatasiz).</summary>
public sealed record UpdateAddressCommand(
    Guid Id,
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
    double? Longitude) : IRequest<ErrorOr<Updated>>;
