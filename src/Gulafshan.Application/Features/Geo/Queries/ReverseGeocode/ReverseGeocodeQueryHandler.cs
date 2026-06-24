using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Geo.Queries.Models;
using Gulafshan.Domain.Errors;
using MediatR;

namespace Gulafshan.Application.Features.Geo.Queries.ReverseGeocode;

internal sealed class ReverseGeocodeQueryHandler(IGeocodingService geocoding)
    : IRequestHandler<ReverseGeocodeQuery, ErrorOr<GeocodeModel>>
{
    public async Task<ErrorOr<GeocodeModel>> Handle(
        ReverseGeocodeQuery request,
        CancellationToken cancellationToken)
    {
        var result = await geocoding.ReverseGeocodeAsync(
            request.Latitude, request.Longitude, cancellationToken);

        return result is null ? DomainErrors.Geo.GeocodeNotFound : result;
    }
}
