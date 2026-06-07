using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Products.Commands.SetPrimaryMedia;

public sealed record SetPrimaryMediaCommand(
    Guid ProductId,
    Guid MediaId) : IRequest<ErrorOr<Updated>>;
