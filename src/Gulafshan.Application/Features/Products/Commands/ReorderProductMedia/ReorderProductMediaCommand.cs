using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Products.Commands.ReorderProductMedia;

public sealed record ReorderProductMediaCommand(
    Guid ProductId,
    List<Guid> MediaIds) : IRequest<ErrorOr<Success>>;
