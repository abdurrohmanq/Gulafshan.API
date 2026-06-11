using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Geo.Queries.GetCities;
using Gulafshan.Application.Features.Geo.Queries.GetCountries;
using Gulafshan.Application.Features.Geo.Queries.GetRegions;
using Gulafshan.Application.Features.Geo.Queries.Models;
using MediatR;

namespace Gulafshan.API.Endpoints.Geo;

internal sealed class GetCountriesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        // Public — manzil formasi (checkout) uchun, mehmonlar ham foydalanadi.
        app.MapGet("/api/v1/geo/countries", async (ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetCountriesQuery(), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetCountries")
        .WithTags("Geo")
        .Produces<IReadOnlyList<CountryModel>>(StatusCodes.Status200OK);
    }
}

internal sealed class GetRegionsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/geo/countries/{countryId:guid}/regions", async (
            Guid countryId,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new GetRegionsQuery(countryId), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetRegions")
        .WithTags("Geo")
        .Produces<IReadOnlyList<RegionModel>>(StatusCodes.Status200OK);
    }
}

internal sealed class GetCitiesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/geo/regions/{regionId:guid}/cities", async (
            Guid regionId,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new GetCitiesQuery(regionId), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetCities")
        .WithTags("Geo")
        .Produces<IReadOnlyList<CityModel>>(StatusCodes.Status200OK);
    }
}
