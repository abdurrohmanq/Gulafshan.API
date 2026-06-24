using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Addresses.Commands.CreateAddress;

internal sealed class CreateAddressCommandHandler(
    IApplicationDbContext db,
    ICustomerContext customerContext)
    : IRequestHandler<CreateAddressCommand, ErrorOr<Guid>>
{
    public async Task<ErrorOr<Guid>> Handle(
        CreateAddressCommand request,
        CancellationToken cancellationToken)
    {
        var customerId = await customerContext.GetCustomerIdAsync(cancellationToken);
        if (customerId is null)
            return DomainErrors.Customer.ProfileRequired;

        var cityExists = await db.Cities.AnyAsync(c => c.Id == request.CityId, cancellationToken);
        if (!cityExists)
            return DomainErrors.City.NotFound;

        var address = Address.Create(
            ownerId: customerId.Value,
            ownerType: AddressOwnerType.Customer,
            label: request.Label,
            cityId: request.CityId,
            district: request.District,
            street: request.Street,
            houseNumber: request.HouseNumber,
            entrance: request.Entrance,
            floor: request.Floor,
            flat: request.Flat,
            doorphone: request.Doorphone,
            referencePoint: request.ReferencePoint,
            latitude: request.Latitude,
            longitude: request.Longitude);

        var hasExisting = await db.Addresses.AnyAsync(
            a => a.OwnerId == customerId.Value && a.OwnerType == AddressOwnerType.Customer,
            cancellationToken);

        // IsDefault so'ralsa — eski default'larni tozalaymiz. Birinchi manzil bo'lsa avtomatik default.
        if (request.IsDefault || !hasExisting)
        {
            await ClearDefaultsAsync(customerId.Value, cancellationToken);
            address.SetAsDefault();
        }

        db.Addresses.Add(address);
        await db.SaveChangesAsync(cancellationToken);

        return address.Id;
    }

    private async Task ClearDefaultsAsync(Guid customerId, CancellationToken cancellationToken)
    {
        var defaults = await db.Addresses
            .Where(a => a.OwnerId == customerId
                        && a.OwnerType == AddressOwnerType.Customer
                        && a.IsDefault)
            .ToListAsync(cancellationToken);

        foreach (var address in defaults)
            address.RemoveDefault();
    }
}
