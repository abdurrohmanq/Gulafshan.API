using ErrorOr;
using Gulafshan.Application.Features.Categories.Queries.Models;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.Application.Features.Categories.Queries.GetCategories;

public sealed record GetCategoriesQuery : FilteringRequest, IRequest<ErrorOr<PagedList<CategoryModel>>>;
