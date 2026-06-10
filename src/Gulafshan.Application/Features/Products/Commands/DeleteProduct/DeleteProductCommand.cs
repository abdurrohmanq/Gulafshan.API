using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Products.Commands.DeleteProduct;

public sealed record DeleteProductCommand(Guid Id) : IRequest<ErrorOr<Deleted>>;
