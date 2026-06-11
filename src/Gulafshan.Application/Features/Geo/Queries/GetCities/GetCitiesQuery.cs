using ErrorOr;
using Gulafshan.Application.Features.Geo.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.Geo.Queries.GetCities;

public sealed record GetCitiesQuery(Guid RegionId) : IRequest<ErrorOr<IReadOnlyList<CityModel>>>;
