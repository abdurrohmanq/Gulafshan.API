using ErrorOr;
using Gulafshan.Application.Features.Geo.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.Geo.Queries.GetRegions;

public sealed record GetRegionsQuery(Guid CountryId) : IRequest<ErrorOr<IReadOnlyList<RegionModel>>>;
