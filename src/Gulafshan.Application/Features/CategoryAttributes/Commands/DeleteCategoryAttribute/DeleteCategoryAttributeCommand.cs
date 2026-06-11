using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.CategoryAttributes.Commands.DeleteCategoryAttribute;

public sealed record DeleteCategoryAttributeCommand(Guid Id) : IRequest<ErrorOr<Deleted>>;
