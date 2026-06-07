using ErrorOr;
using Gulafshan.Application.Features.Sellers.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.Sellers.Queries.GetSellerById;

public sealed record GetSellerByIdQuery(Guid Id) : IRequest<ErrorOr<SellerModel>>;
