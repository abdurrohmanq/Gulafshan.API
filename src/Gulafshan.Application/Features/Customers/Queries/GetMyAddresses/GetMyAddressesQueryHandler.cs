using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Customers.Queries.Models;
using Gulafshan.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Customers.Queries.GetMyAddresses;

internal sealed class GetMyAddressesQueryHandler(
    IApplicationDbContext db,
    ICustomerContext customerContext)
    : IRequestHandler<GetMyAddressesQuery, ErrorOr<IReadOnlyList<AddressModel>>>
{
    public async Task<ErrorOr<IReadOnlyList<AddressModel>>> Handle(
        GetMyAddressesQuery request,
        CancellationToken cancellationToken)
    {
        var customerId = await customerContext.GetCustomerIdAsync(cancellationToken);
        if (customerId is null)
            return new List<AddressModel>();

        var defaultAddressId = await db.Customers
            .Where(c => c.Id == customerId.Value)
            .Select(c => c.AddressId)
            .FirstOrDefaultAsync(cancellationToken);

        var addresses = await db.Addresses
            .AsNoTracking()
            .Where(a => a.OwnerId == customerId.Value && a.OwnerType == AddressOwnerType.Customer)
            .OrderByDescending(a => a.Id == defaultAddressId)
            .Select(a => new AddressModel
            {
                Id = a.Id,
                Label = a.Label,
                CityId = a.CityId,
                CityName = a.City.Name,
                RegionName = a.City.Region.Name,
                District = a.District,
                Street = a.Street,
                HouseNumber = a.HouseNumber,
                ReferencePoint = a.ReferencePoint,
                IsDefault = a.Id == defaultAddressId
            })
            .ToListAsync(cancellationToken);

        return addresses;
    }
}
