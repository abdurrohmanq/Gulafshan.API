using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Sellers.Queries.GetSellerIdsByUserId;

public sealed record GetSellerIdsByUserIdQuery(Guid UserId) : IRequest<ErrorOr<(Guid SellerId, Guid StoreId)>>;
