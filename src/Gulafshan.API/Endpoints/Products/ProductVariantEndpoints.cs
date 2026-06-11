using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Products.Commands.AddVariant;
using Gulafshan.Application.Features.Products.Commands.AdjustVariantStock;
using Gulafshan.Application.Features.Products.Commands.RemoveVariant;
using Gulafshan.Application.Features.Products.Commands.SetVariantActive;
using Gulafshan.Application.Features.Products.Commands.UpdateVariant;
using MediatR;

namespace Gulafshan.API.Endpoints.Products;

internal sealed class AddVariantEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/products/{productId:guid}/variants", async (
            Guid productId,
            AddVariantRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var command = new AddVariantCommand(
                productId, request.Sku, request.Price, request.CompareAtPrice,
                request.StockQuantity, request.PotSize, request.HeightCm, request.AgeMonths);

            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Created($"/api/v1/products/variants/{result.Value}", result.Value);
        })
        .WithName("AddVariant")
        .WithTags("Product Variants")
        .RequireAuthorization()
        .Produces<Guid>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);
    }
}

internal sealed class UpdateVariantEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/products/variants/{variantId:guid}", async (
            Guid variantId,
            UpdateVariantRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var command = new UpdateVariantCommand(
                variantId, request.Price, request.CompareAtPrice,
                request.StockQuantity, request.PotSize, request.HeightCm, request.AgeMonths);

            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("UpdateVariant")
        .WithTags("Product Variants")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class RemoveVariantEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/v1/products/variants/{variantId:guid}", async (
            Guid variantId,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new RemoveVariantCommand(variantId), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("RemoveVariant")
        .WithTags("Product Variants")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class AdjustVariantStockEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/products/variants/{variantId:guid}/stock", async (
            Guid variantId,
            AdjustVariantStockRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(
                new AdjustVariantStockCommand(variantId, request.Quantity), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("AdjustVariantStock")
        .WithTags("Product Variants")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class SetVariantActiveEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/products/variants/{variantId:guid}/active", async (
            Guid variantId,
            SetVariantActiveRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(
                new SetVariantActiveCommand(variantId, request.IsActive), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("SetVariantActive")
        .WithTags("Product Variants")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed record AddVariantRequest(
    string? Sku,
    decimal Price,
    decimal? CompareAtPrice,
    int StockQuantity,
    string? PotSize,
    float? HeightCm,
    int? AgeMonths);

internal sealed record UpdateVariantRequest(
    decimal Price,
    decimal? CompareAtPrice,
    int StockQuantity,
    string? PotSize,
    float? HeightCm,
    int? AgeMonths);

internal sealed record AdjustVariantStockRequest(int Quantity);
internal sealed record SetVariantActiveRequest(bool IsActive);
