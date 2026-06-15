using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Sellers.Commands.RejectSeller;

public sealed record RejectSellerCommand(Guid SellerId, string Reason) : IRequest<ErrorOr<Updated>>;
