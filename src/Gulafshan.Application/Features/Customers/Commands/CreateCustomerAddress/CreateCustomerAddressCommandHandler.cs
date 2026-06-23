using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Customers.Commands.CreateCustomerAddress;

internal sealed class CreateCustomerAddressCommandHandler(
    IApplicationDbContext db,
    ICustomerContext customerContext)
    : IRequestHandler<CreateCustomerAddressCommand, ErrorOr<Guid>>
{
    public async Task<ErrorOr<Guid>> Handle(
        CreateCustomerAddressCommand request,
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
            label: string.IsNullOrWhiteSpace(request.Label) ? "Uy" : request.Label,
            cityId: request.CityId,
            district: request.District,
            street: request.Street,
            houseNumber: request.HouseNumber,
            referencePoint: request.ReferencePoint);

        db.Addresses.Add(address);

        // Birinchi manzil bo'lsa — uni default qilamiz.
        var customer = await db.Customers
            .FirstOrDefaultAsync(c => c.Id == customerId.Value, cancellationToken);
        if (customer is not null && customer.AddressId is null)
            customer.SetAddress(address.Id);

        await db.SaveChangesAsync(cancellationToken);

        return address.Id;
    }
}
