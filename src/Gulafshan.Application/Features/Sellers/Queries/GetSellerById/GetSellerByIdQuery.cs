using ErrorOr;
using Gulafshan.Application.Features.Sellers.Common;
using MediatR;

namespace Gulafshan.Application.Features.Sellers.Queries.GetSellerById;

public sealed record GetSellerByIdQuery(Guid Id) : IRequest<ErrorOr<SellerResponse>>;
