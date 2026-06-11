using ErrorOr;
using Gulafshan.Application.Features.Geo.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.Geo.Queries.GetCountries;

public sealed record GetCountriesQuery : IRequest<ErrorOr<IReadOnlyList<CountryModel>>>;
