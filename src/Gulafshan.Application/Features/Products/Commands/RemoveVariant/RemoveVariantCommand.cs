using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Products.Commands.RemoveVariant;

public sealed record RemoveVariantCommand(Guid VariantId) : IRequest<ErrorOr<Deleted>>;
