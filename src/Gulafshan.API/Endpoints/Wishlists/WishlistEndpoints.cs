using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Wishlists.Commands.AddToWishlist;
using Gulafshan.Application.Features.Wishlists.Commands.RemoveFromWishlist;
using Gulafshan.Application.Features.Wishlists.Queries.GetMyWishlist;
using MediatR;

namespace Gulafshan.API.Endpoints.Wishlists;

internal sealed class GetMyWishlistEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        // Joriy mijozning sevimlilaridagi mahsulot Id'lari (yurakcha holati + favorites sahifasi).
        app.MapGet("/api/v1/wishlists", async (
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new GetMyWishlistQuery(), ct);

            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetMyWishlist")
        .WithTags("Wishlist")
        .RequireAuthorization()
        .Produces<IReadOnlyList<Guid>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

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
                : Results.NoContent();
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
