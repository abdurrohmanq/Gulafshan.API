using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Products.Commands.CreateProduct;
using Gulafshan.Application.Features.Products.Commands.DeleteProduct;
using Gulafshan.Application.Features.Products.Commands.ReindexProducts;
using Gulafshan.Application.Features.Products.Commands.SetProductFeatured;
using Gulafshan.Application.Features.Products.Commands.UpdateProduct;
using Gulafshan.Application.Features.Products.Common;
using Gulafshan.Application.Features.Products.Queries.GetProductById;
using Gulafshan.Application.Features.Products.Queries.GetProducts;
using Gulafshan.Application.Features.Products.Queries.Models;
using Gulafshan.Application.Features.Products.Search;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.API.Endpoints.Products;

internal sealed class CreateProductEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/products", async (
            CreateProductCommand command,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Created($"/api/v1/products/{result.Value}", result.Value);
        })
        .WithName("CreateProduct")
        .WithTags("Products")
        .RequireAuthorization()
        .Produces(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);
    }
}

internal sealed class UpdateProductEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/products/{id:guid}", async (
            Guid id,
            UpdateProductRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var command = new UpdateProductCommand(
                id,
                request.CategoryId,
                request.Name, request.Slug,
                request.Description, request.ShortDescription,
                request.Pricing, request.CareGuide, request.Attributes);

            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("UpdateProduct")
        .WithTags("Products")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);
    }
}

internal sealed class SetProductFeaturedEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/products/{id:guid}/featured", async (
            Guid id,
            SetProductFeaturedRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new SetProductFeaturedCommand(id, request.IsFeatured), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("SetProductFeatured")
        .WithTags("Products")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class DeleteProductEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/v1/products/{id:guid}", async (
            Guid id,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new DeleteProductCommand(id), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("DeleteProduct")
        .WithTags("Products")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class GetProductsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/products/list", async (
            GetProductsQuery query,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(query, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetProducts")
        .WithTags("Products")
        .Produces<PagedList<ProductModel>>(StatusCodes.Status200OK);
    }
}

internal sealed class SearchProductsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/products/search", async (
            SearchProductsQuery query,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(query, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("SearchProducts")
        .WithTags("Products")
        .Produces<ProductSearchResult>(StatusCodes.Status200OK);
    }
}

internal sealed class GetSimilarProductsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/products/{id:guid}/similar", async (
            Guid id,
            ISender sender,
            CancellationToken ct,
            int size = 6) =>
        {
            var result = await sender.Send(new GetSimilarProductsQuery(id, size), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetSimilarProducts")
        .WithTags("Products")
        .Produces<List<ProductSearchModel>>(StatusCodes.Status200OK);
    }
}

internal sealed class ReindexProductsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/products/reindex", async (
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new ReindexProductsCommand(), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("ReindexProducts")
        .WithTags("Products")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class GetProductByIdEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/products/{id:guid}", async (
            Guid id,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new GetProductByIdQuery(id), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetProductById")
        .WithTags("Products")
        .Produces<ProductDetailsModel>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed record UpdateProductRequest(
    Guid CategoryId,
    string Name,
    string Slug,
    string Description,
    string ShortDescription,
    ProductPricingData Pricing,
    CareGuideData? CareGuide,
    IReadOnlyList<ProductAttributeData>? Attributes);

internal sealed record SetProductFeaturedRequest(bool IsFeatured);
