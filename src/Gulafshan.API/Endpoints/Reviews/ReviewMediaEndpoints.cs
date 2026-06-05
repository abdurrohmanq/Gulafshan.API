using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Reviews.Commands.DeleteReviewMedia;
using Gulafshan.Application.Features.Reviews.Commands.UploadReviewMedia;
using MediatR;

namespace Gulafshan.API.Endpoints.Reviews;

internal sealed class UploadReviewMediaEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/reviews/{reviewId:guid}/media", async (
            Guid reviewId,
            IFormFile file,
            ISender sender,
            CancellationToken ct) =>
        {
            using var stream = file.OpenReadStream();

            var command = new UploadReviewMediaCommand(
                reviewId,
                stream,
                file.FileName,
                file.ContentType,
                file.Length);

            var result = await sender.Send(command, ct);

            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Created(
                    $"/api/v1/reviews/{reviewId}/media/{result.Value.MediaId}",
                    result.Value);
        })
        .WithName("UploadReviewMedia")
        .WithTags("Review Media")
        .RequireAuthorization()
        .DisableAntiforgery()
        .Accepts<IFormFile>("multipart/form-data")
        .Produces<UploadReviewMediaResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class DeleteReviewMediaEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/v1/reviews/{reviewId:guid}/media/{mediaId:guid}", async (
            Guid reviewId,
            Guid mediaId,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new DeleteReviewMediaCommand(reviewId, mediaId), ct);

            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("DeleteReviewMedia")
        .WithTags("Review Media")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}
