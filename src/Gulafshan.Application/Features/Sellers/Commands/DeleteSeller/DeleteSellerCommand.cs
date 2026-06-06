using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Sellers.Commands.DeleteSeller;

public sealed record DeleteSellerCommand(Guid Id) : IRequest<ErrorOr<Deleted>>;
