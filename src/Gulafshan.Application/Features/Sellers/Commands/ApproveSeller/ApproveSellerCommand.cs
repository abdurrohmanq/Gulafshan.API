using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Sellers.Commands.ApproveSeller;

public sealed record ApproveSellerCommand(Guid SellerId) : IRequest<ErrorOr<Updated>>;
