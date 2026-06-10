using ErrorOr;
using Gulafshan.Application.Features.Categories.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.Categories.Queries.GetCategoryById;

public sealed record GetCategoryByIdQuery(Guid Id) : IRequest<ErrorOr<CategoryModel>>;
