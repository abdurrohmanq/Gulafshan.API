using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Stores.Commands.CreateStore;
using Gulafshan.Application.Features.Stores.Commands.DeleteStore;
using Gulafshan.Application.Features.Stores.Commands.UpdateStore;
using Gulafshan.Application.Features.Stores.Queries.GetStoreById;
using Gulafshan.Application.Features.Stores.Queries.GetStores;
using Gulafshan.Application.Features.Stores.Queries.Models;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.API.Endpoints.Stores;

internal sealed class CreateStoreEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/stores", async (
            CreateStoreCommand command,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Created($"/api/v1/stores/{result.Value}", result.Value);
        })
        .WithName("CreateStore")
        .WithTags("Stores")
        .RequireAuthorization()
        .Produces(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);
    }
}

internal sealed class UpdateStoreEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/stores/{id:guid}", async (
            Guid id,
            UpdateStoreRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var command = new UpdateStoreCommand(
                id,
                request.Name, request.Description, request.Slug,
                request.PhoneNumber, request.Email, request.About);

            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("UpdateStore")
        .WithTags("Stores")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);
    }
}

internal sealed class DeleteStoreEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/v1/stores/{id:guid}", async (
            Guid id,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new DeleteStoreCommand(id), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("DeleteStore")
        .WithTags("Stores")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);
    }
}

internal sealed class GetStoresEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/stores/list", async (
            GetStoresQuery query,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(query, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetStores")
        .WithTags("Stores")
        .Produces<PagedList<StoreModel>>(StatusCodes.Status200OK);
    }
}

internal sealed class GetStoreByIdEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/stores/{id:guid}", async (
            Guid id,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new GetStoreByIdQuery(id), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetStoreById")
        .WithTags("Stores")
        .Produces<StoreModel>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed record UpdateStoreRequest(
    string Name,
    string Description,
    string Slug,
    string PhoneNumber,
    string? Email,
    string? About);
