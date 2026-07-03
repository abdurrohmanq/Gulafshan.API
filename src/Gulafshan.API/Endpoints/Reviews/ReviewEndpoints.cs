using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Reviews.Commands.ApproveReview;
using Gulafshan.Application.Features.Reviews.Commands.CreateReview;
using Gulafshan.Application.Features.Reviews.Commands.DeleteReview;
using Gulafshan.Application.Features.Reviews.Commands.RejectReview;
using Gulafshan.Application.Features.Reviews.Commands.UpdateReview;
using Gulafshan.Application.Features.Reviews.Queries.GetMyReviews;
using Gulafshan.Application.Features.Reviews.Queries.GetProductReviews;
using Gulafshan.Application.Features.Reviews.Queries.GetReviews;
using Gulafshan.Application.Features.Reviews.Queries.Models;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.API.Endpoints.Reviews;

internal sealed class GetProductReviewsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        // Public — tasdiqlangan sharhlar.
        app.MapPost("/api/v1/products/{productId:guid}/reviews/list", async (
            Guid productId,
            GetProductReviewsQuery query,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(query with { ProductId = productId }, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetProductReviews")
        .WithTags("Reviews")
        .Produces<PagedList<ReviewModel>>(StatusCodes.Status200OK);
    }
}

internal sealed class GetReviewsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        // Admin — barcha sharhlar moderatsiya uchun (ixtiyoriy status filtri).
        app.MapPost("/api/v1/reviews/admin/list", async (
            GetReviewsQuery query,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(query, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetReviewsForAdmin")
        .WithTags("Reviews")
        .RequireAuthorization()
        .Produces<PagedList<ReviewModel>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class GetMyReviewsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/reviews/my/list", async (
            GetMyReviewsQuery query,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(query, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetMyReviews")
        .WithTags("Reviews")
        .RequireAuthorization()
        .Produces<PagedList<ReviewModel>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class CreateReviewEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/reviews", async (
            CreateReviewCommand command,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Created($"/api/v1/reviews/{result.Value}", result.Value);
        })
        .WithName("CreateReview")
        .WithTags("Reviews")
        .RequireAuthorization()
        .Produces<Guid>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);
    }
}

internal sealed class UpdateReviewEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/reviews/{id:guid}", async (
            Guid id,
            UpdateReviewRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new UpdateReviewCommand(id, request.Rating, request.Comment), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("UpdateReview")
        .WithTags("Reviews")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class DeleteReviewEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/v1/reviews/{id:guid}", async (
            Guid id,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new DeleteReviewCommand(id), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("DeleteReview")
        .WithTags("Reviews")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class ApproveReviewEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/reviews/{id:guid}/approve", async (
            Guid id,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new ApproveReviewCommand(id), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("ApproveReview")
        .WithTags("Reviews")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class RejectReviewEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/reviews/{id:guid}/reject", async (
            Guid id,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new RejectReviewCommand(id), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("RejectReview")
        .WithTags("Reviews")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed record UpdateReviewRequest(int Rating, string? Comment);
