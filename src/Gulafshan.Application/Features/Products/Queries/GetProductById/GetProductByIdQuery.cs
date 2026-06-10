using ErrorOr;
using Gulafshan.Application.Features.Products.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.Products.Queries.GetProductById;

public sealed record GetProductByIdQuery(Guid Id) : IRequest<ErrorOr<ProductDetailsModel>>;
