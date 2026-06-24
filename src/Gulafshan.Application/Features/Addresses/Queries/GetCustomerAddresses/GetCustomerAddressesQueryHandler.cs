using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Addresses.Queries.Models;
using Gulafshan.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Addresses.Queries.GetCustomerAddresses;

internal sealed class GetCustomerAddressesQueryHandler(
    IApplicationDbContext db,
    ICustomerContext customerContext)
    : IRequestHandler<GetCustomerAddressesQuery, ErrorOr<IReadOnlyList<AddressModel>>>
{
    public async Task<ErrorOr<IReadOnlyList<AddressModel>>> Handle(
        GetCustomerAddressesQuery request,
        CancellationToken cancellationToken)
    {
        var customerId = await customerContext.GetCustomerIdAsync(cancellationToken);
        if (customerId is null)
            return new List<AddressModel>();

        // Location.Y/.X → ST_Y/ST_X (NTS provayderi tarjima qiladi). FullAddress xotirada quriladi.
        var rows = await db.Addresses
            .AsNoTracking()
            .Where(a => a.OwnerId == customerId.Value && a.OwnerType == AddressOwnerType.Customer)
            .OrderByDescending(a => a.IsDefault)
            .Select(a => new
            {
                a.Id,
                a.Label,
                a.CityId,
                CityName = a.City.Name,
                RegionName = a.City.Region.Name,
                a.District,
                a.Street,
                a.HouseNumber,
                a.Entrance,
                a.Floor,
                a.Flat,
                a.Doorphone,
                a.ReferencePoint,
                Latitude = a.Location != null ? (double?)a.Location.Y : null,
                Longitude = a.Location != null ? (double?)a.Location.X : null,
                a.IsDefault
            })
            .ToListAsync(cancellationToken);

        var models = rows
            .Select(r => new AddressModel
            {
                Id = r.Id,
                Label = r.Label,
                CityId = r.CityId,
                CityName = r.CityName,
                RegionName = r.RegionName,
                District = r.District,
                Street = r.Street,
                HouseNumber = r.HouseNumber,
                Entrance = r.Entrance,
                Floor = r.Floor,
                Flat = r.Flat,
                Doorphone = r.Doorphone,
                ReferencePoint = r.ReferencePoint,
                Latitude = r.Latitude,
                Longitude = r.Longitude,
                IsDefault = r.IsDefault,
                FullAddress = BuildFullAddress(r.CityName, r.District, r.Street, r.HouseNumber, r.Flat)
            })
            .ToList();

        return models;
    }

    private static string BuildFullAddress(string city, string district, string street, string house, string? flat)
    {
        var parts = new List<string> { city, district, street, house };
        if (!string.IsNullOrEmpty(flat))
            parts.Add($"kv. {flat}");
        return string.Join(", ", parts.Where(p => !string.IsNullOrEmpty(p)));
    }
}
