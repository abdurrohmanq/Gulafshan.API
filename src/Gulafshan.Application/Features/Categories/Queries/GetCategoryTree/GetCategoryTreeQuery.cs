using ErrorOr;
using Gulafshan.Application.Features.Categories.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.Categories.Queries.GetCategoryTree;

public sealed record GetCategoryTreeQuery : IRequest<ErrorOr<List<CategoryTreeModel>>>;
