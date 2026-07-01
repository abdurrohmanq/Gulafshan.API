using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Categories.Commands.CreateCategory;
using Gulafshan.Application.Features.Categories.Commands.DeleteCategory;
using Gulafshan.Application.Features.Categories.Commands.SetCategoryFiscal;
using Gulafshan.Application.Features.Categories.Commands.UpdateCategory;
using Gulafshan.Application.Features.Categories.Queries.GetCategories;
using Gulafshan.Application.Features.Categories.Queries.GetCategoryById;
using Gulafshan.Application.Features.Categories.Queries.GetCategoryTree;
using Gulafshan.Application.Features.Categories.Queries.Models;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.API.Endpoints.Categories;

internal sealed class CreateCategoryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/categories", async (
            CreateCategoryCommand command,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Created($"/api/v1/categories/{result.Value}", result.Value);
        })
        .WithName("CreateCategory")
        .WithTags("Categories")
        .RequireAuthorization()
        .Produces(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);
    }
}

internal sealed class UpdateCategoryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/categories/{id:guid}", async (
            Guid id,
            UpdateCategoryRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var command = new UpdateCategoryCommand(
                id,
                request.Name, request.NameRu, request.NameEn, request.NameKa,
                request.Slug, request.Description, request.ParentId,
                request.SortOrder, request.IsActive, request.RequiresCareGuide);

            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("UpdateCategory")
        .WithTags("Categories")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);
    }
}

internal sealed class DeleteCategoryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/v1/categories/{id:guid}", async (
            Guid id,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new DeleteCategoryCommand(id), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("DeleteCategory")
        .WithTags("Categories")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);
    }
}

internal sealed class GetCategoriesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/categories/list", async (
            GetCategoriesQuery query,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(query, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetCategories")
        .WithTags("Categories")
        .Produces<PagedList<CategoryModel>>(StatusCodes.Status200OK);
    }
}

internal sealed class GetCategoryByIdEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/categories/{id:guid}", async (
            Guid id,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new GetCategoryByIdQuery(id), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetCategoryById")
        .WithTags("Categories")
        .Produces<CategoryModel>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class GetCategoryTreeEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/categories/tree", async (
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new GetCategoryTreeQuery(), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetCategoryTree")
        .WithTags("Categories")
        .Produces<List<CategoryTreeModel>>(StatusCodes.Status200OK);
    }
}

internal sealed record UpdateCategoryRequest(
    string Name,
    string NameRu,
    string? NameEn,
    string? NameKa,
    string Slug,
    string? Description,
    Guid? ParentId,
    int SortOrder,
    bool IsActive,
    bool RequiresCareGuide);

/// <summary>PUT /api/v1/categories/{id}/fiscal — fiskal (Payme cheki) ma'lumotlari. Odatda barg kategoriyaga.</summary>
internal sealed class SetCategoryFiscalEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/categories/{id:guid}/fiscal", async (
            Guid id,
            SetCategoryFiscalRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var command = new SetCategoryFiscalCommand(id, request.MxikCode, request.PackageCode, request.VatPercent);
            var result = await sender.Send(command, ct);
            return result.IsError ? result.Errors.ToProblemDetails() : Results.NoContent();
        })
        .WithName("SetCategoryFiscal")
        .WithTags("Categories")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed record SetCategoryFiscalRequest(string? MxikCode, string? PackageCode, decimal? VatPercent);
