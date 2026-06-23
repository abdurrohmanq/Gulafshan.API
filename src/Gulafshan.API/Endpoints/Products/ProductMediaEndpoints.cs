using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Products.Commands.AssignMediaToVariant;
using Gulafshan.Application.Features.Products.Commands.DeleteProductMedia;
using Gulafshan.Application.Features.Products.Commands.ReorderProductMedia;
using Gulafshan.Application.Features.Products.Commands.SetPrimaryMedia;
using Gulafshan.Application.Features.Products.Commands.UploadProductMedia;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Gulafshan.API.Endpoints.Products;

internal sealed class UploadProductMediaEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/products/{productId:guid}/media", async (
            Guid productId,
            [FromQuery] Guid? variantId,
            IFormFile file,
            ISender sender,
            CancellationToken ct) =>
        {
            using var stream = file.OpenReadStream();

            var command = new UploadProductMediaCommand(
                productId,
                variantId,
                stream,
                file.FileName,
                file.ContentType,
                file.Length);

            var result = await sender.Send(command, ct);

            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Created(
                    $"/api/v1/products/{productId}/media/{result.Value}",
                    result.Value);
        })
        .WithName("UploadProductMedia")
        .WithTags("Product Media")
        .RequireAuthorization()
        .DisableAntiforgery()
        .Accepts<IFormFile>("multipart/form-data")
        .Produces(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class DeleteProductMediaEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/v1/products/{productId:guid}/media/{mediaId:guid}", async (
            Guid productId,
            Guid mediaId,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new DeleteProductMediaCommand(productId, mediaId), ct);

            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("DeleteProductMedia")
        .WithTags("Product Media")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class ReorderProductMediaEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/products/{productId:guid}/media/reorder", async (
            Guid productId,
            [FromBody] List<Guid> mediaIds,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new ReorderProductMediaCommand(productId, mediaIds), ct);

            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("ReorderProductMedia")
        .WithTags("Product Media")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class AssignMediaToVariantEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/products/{productId:guid}/media/{mediaId:guid}/variant", async (
            Guid productId,
            Guid mediaId,
            [FromBody] AssignMediaVariantRequest body,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(
                new AssignMediaToVariantCommand(productId, mediaId, body.VariantId), ct);

            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("AssignMediaToVariant")
        .WithTags("Product Media")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed record AssignMediaVariantRequest(Guid? VariantId);

internal sealed class SetPrimaryMediaEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/products/{productId:guid}/media/{mediaId:guid}/primary", async (
            Guid productId,
            Guid mediaId,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new SetPrimaryMediaCommand(productId, mediaId), ct);

            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("SetPrimaryMedia")
        .WithTags("Product Media")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
