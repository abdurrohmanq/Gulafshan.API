using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Addresses.Commands.UpdateAddress;

internal sealed class UpdateAddressCommandHandler(
    IApplicationDbContext db,
    ICustomerContext customerContext)
    : IRequestHandler<UpdateAddressCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        UpdateAddressCommand request,
        CancellationToken cancellationToken)
    {
        var customerId = await customerContext.GetCustomerIdAsync(cancellationToken);
        if (customerId is null)
            return DomainErrors.Customer.ProfileRequired;

        var address = await db.Addresses
            .FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

        if (address is null)
            return DomainErrors.Address.NotFound;

        if (address.OwnerType != AddressOwnerType.Customer || address.OwnerId != customerId.Value)
            return DomainErrors.Address.Forbidden;

        var cityExists = await db.Cities.AnyAsync(c => c.Id == request.CityId, cancellationToken);
        if (!cityExists)
            return DomainErrors.City.NotFound;

        address.Update(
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

        await db.SaveChangesAsync(cancellationToken);

        return Result.Updated;
    }
}
