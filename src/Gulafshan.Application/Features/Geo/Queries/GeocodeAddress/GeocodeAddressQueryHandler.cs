using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Geo.Queries.Models;
using Gulafshan.Domain.Errors;
using MediatR;

namespace Gulafshan.Application.Features.Geo.Queries.GeocodeAddress;

internal sealed class GeocodeAddressQueryHandler(IGeocodingService geocoding)
    : IRequestHandler<GeocodeAddressQuery, ErrorOr<GeocodeModel>>
{
    public async Task<ErrorOr<GeocodeModel>> Handle(
        GeocodeAddressQuery request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Query))
            return DomainErrors.Geo.GeocodeNotFound;

        var result = await geocoding.GeocodeAsync(request.Query, cancellationToken);
        return result is null ? DomainErrors.Geo.GeocodeNotFound : result;
    }
}
