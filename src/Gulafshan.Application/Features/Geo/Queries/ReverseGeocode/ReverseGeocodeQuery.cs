using ErrorOr;
using Gulafshan.Application.Features.Geo.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.Geo.Queries.ReverseGeocode;

/// <summary>Koordinatani manzil komponentlariga aylantiradi (reverse geocoding).</summary>
public sealed record ReverseGeocodeQuery(double Latitude, double Longitude) : IRequest<ErrorOr<GeocodeModel>>;
