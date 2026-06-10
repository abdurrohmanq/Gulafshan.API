using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Stores.Commands.CreateStore;

internal sealed class CreateStoreCommandHandler(IApplicationDbContext db)
    : IRequestHandler<CreateStoreCommand, ErrorOr<Guid>>
{
    public async Task<ErrorOr<Guid>> Handle(
        CreateStoreCommand request,
        CancellationToken cancellationToken)
    {
        var slugTaken = await db.Stores
            .AnyAsync(s => s.Slug == request.Slug, cancellationToken);

        if (slugTaken)
            return DomainErrors.Store.SlugAlreadyExists;

        var cityExists = await db.Cities
            .AnyAsync(c => c.Id == request.Address.CityId, cancellationToken);

        if (!cityExists)
            return DomainErrors.City.NotFound;

        var store = Store.Create(
            request.Name,
            request.Description,
            request.Slug,
            request.PhoneNumber,
            request.Email,
            request.About);

        var address = Address.Create(
            ownerId: store.Id,
            ownerType: AddressOwnerType.Store,
            label: request.Name,
            cityId: request.Address.CityId,
            district: request.Address.District,
            street: request.Address.Street,
            houseNumber: request.Address.HouseNumber,
            referencePoint: request.Address.ReferencePoint,
            latitude: request.Address.Latitude,
            longitude: request.Address.Longitude);

        store.SetAddress(address.Id);

        db.Addresses.Add(address);
        db.Stores.Add(store);
        await db.SaveChangesAsync(cancellationToken);

        return store.Id;
    }
}
