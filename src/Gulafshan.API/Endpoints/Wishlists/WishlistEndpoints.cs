using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Wishlists.Commands.AddToWishlist;
using Gulafshan.Application.Features.Wishlists.Commands.RemoveFromWishlist;
using MediatR;

namespace Gulafshan.API.Endpoints.Wishlists;

internal sealed class AddToWishlistEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/wishlists/{productId:guid}", async (
            Guid productId,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new AddToWishlistCommand(productId), ct);

            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Created($"/api/v1/wishlists/{productId}", null);
        })
        .WithName("AddToWishlist")
        .WithTags("Wishlist")
        .RequireAuthorization()
        .Produces(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class RemoveFromWishlistEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/v1/wishlists/{productId:guid}", async (
            Guid productId,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new RemoveFromWishlistCommand(productId), ct);

            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("RemoveFromWishlist")
        .WithTags("Wishlist")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}
