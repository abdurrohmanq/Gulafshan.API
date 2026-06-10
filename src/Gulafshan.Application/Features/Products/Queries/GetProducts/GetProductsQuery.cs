using ErrorOr;
using Gulafshan.Application.Features.Products.Queries.Models;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.Application.Features.Products.Queries.GetProducts;

public sealed record GetProductsQuery : FilteringRequest, IRequest<ErrorOr<PagedList<ProductModel>>>;
