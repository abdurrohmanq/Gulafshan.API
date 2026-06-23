using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Products.Commands.AssignMediaToVariant;

public sealed record AssignMediaToVariantCommand(
    Guid ProductId,
    Guid MediaId,
    Guid? VariantId) : IRequest<ErrorOr<Updated>>;
