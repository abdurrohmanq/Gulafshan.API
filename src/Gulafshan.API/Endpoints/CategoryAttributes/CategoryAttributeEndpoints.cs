using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.CategoryAttributes.Commands.CreateCategoryAttribute;
using Gulafshan.Application.Features.CategoryAttributes.Commands.DeleteCategoryAttribute;
using Gulafshan.Application.Features.CategoryAttributes.Commands.UpdateCategoryAttribute;
using Gulafshan.Application.Features.CategoryAttributes.Queries.GetCategoryAttributes;
using Gulafshan.Application.Features.CategoryAttributes.Queries.Models;
using Gulafshan.Domain.Enums;
using MediatR;

namespace Gulafshan.API.Endpoints.CategoryAttributes;

internal sealed class GetCategoryAttributesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        // Public — filtr paneli va mahsulot formasi uchun (meros bilan).
        app.MapGet("/api/v1/categories/{categoryId:guid}/attributes", async (
            Guid categoryId,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new GetCategoryAttributesQuery(categoryId), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetCategoryAttributes")
        .WithTags("Category Attributes")
        .Produces<IReadOnlyList<CategoryAttributeModel>>(StatusCodes.Status200OK);
    }
}

internal sealed class CreateCategoryAttributeEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/categories/{categoryId:guid}/attributes", async (
            Guid categoryId,
            CreateCategoryAttributeRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var command = new CreateCategoryAttributeCommand(
                categoryId, request.Name, request.Slug, request.Type,
                request.Options, request.Unit, request.SortOrder,
                request.IsRequired, request.IsFilterable);

            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Created($"/api/v1/categories/attributes/{result.Value}", result.Value);
        })
        .WithName("CreateCategoryAttribute")
        .WithTags("Category Attributes")
        .RequireAuthorization()
        .Produces<Guid>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);
    }
}

internal sealed class UpdateCategoryAttributeEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/categories/attributes/{id:guid}", async (
            Guid id,
            UpdateCategoryAttributeRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var command = new UpdateCategoryAttributeCommand(
                id, request.Name, request.Slug, request.Type,
                request.Options, request.Unit, request.SortOrder,
                request.IsRequired, request.IsFilterable);

            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("UpdateCategoryAttribute")
        .WithTags("Category Attributes")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);
    }
}

internal sealed class DeleteCategoryAttributeEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/v1/categories/attributes/{id:guid}", async (
            Guid id,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new DeleteCategoryAttributeCommand(id), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("DeleteCategoryAttribute")
        .WithTags("Category Attributes")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed record CreateCategoryAttributeRequest(
    string Name,
    string Slug,
    AttributeType Type,
    List<string> Options,
    string? Unit,
    int SortOrder,
    bool IsRequired,
    bool IsFilterable);

internal sealed record UpdateCategoryAttributeRequest(
    string Name,
    string Slug,
    AttributeType Type,
    List<string> Options,
    string? Unit,
    int SortOrder,
    bool IsRequired,
    bool IsFilterable);
