using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Cart.Commands.AddToCart;
using Gulafshan.Application.Features.Cart.Commands.ClearCart;
using Gulafshan.Application.Features.Cart.Commands.RemoveFromCart;
using Gulafshan.Application.Features.Cart.Commands.UpdateCartItem;
using Gulafshan.Application.Features.Cart.Queries.GetMyCart;
using Gulafshan.Application.Features.Cart.Queries.Models;
using Gulafshan.Application.Features.Cart.Queries.PreviewCart;
using MediatR;

namespace Gulafshan.API.Endpoints.Cart;

internal sealed class PreviewCartEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        // Public — mehmon savatini (localStorage) narx/stok bilan render qilish uchun.
        app.MapPost("/api/v1/cart/preview", async (
            PreviewCartRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new PreviewCartQuery(request.VariantIds), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("PreviewCart")
        .WithTags("Cart")
        .Produces<IReadOnlyList<CartItemPreviewModel>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest);
    }
}

internal sealed class GetMyCartEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/cart", async (ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetMyCartQuery(), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetMyCart")
        .WithTags("Cart")
        .RequireAuthorization()
        .Produces<CartModel>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class AddToCartEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/cart/items", async (
            AddToCartCommand command,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("AddToCart")
        .WithTags("Cart")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class UpdateCartItemEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/cart/items/{variantId:guid}", async (
            Guid variantId,
            UpdateCartItemRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new UpdateCartItemCommand(variantId, request.Quantity), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("UpdateCartItem")
        .WithTags("Cart")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class RemoveFromCartEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/v1/cart/items/{variantId:guid}", async (
            Guid variantId,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new RemoveFromCartCommand(variantId), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("RemoveFromCart")
        .WithTags("Cart")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class ClearCartEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/v1/cart", async (ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new ClearCartCommand(), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("ClearCart")
        .WithTags("Cart")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed record UpdateCartItemRequest(int Quantity);

internal sealed record PreviewCartRequest(IReadOnlyList<Guid> VariantIds);
