using ErrorOr;
using Gulafshan.Application.Features.Geo.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.Geo.Queries.GeocodeAddress;

/// <summary>Manzil matnini koordinata + komponentlarga aylantiradi (forward geocoding).</summary>
public sealed record GeocodeAddressQuery(string Query) : IRequest<ErrorOr<GeocodeModel>>;
