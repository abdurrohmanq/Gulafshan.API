using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Products.Commands.DeleteProductMedia;

public sealed record DeleteProductMediaCommand(
    Guid ProductId,
    Guid MediaId) : IRequest<ErrorOr<Deleted>>;
