using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Stores.Commands.DeleteStoreCover;
using Gulafshan.Application.Features.Stores.Commands.UploadStoreCover;
using MediatR;

namespace Gulafshan.API.Endpoints.Stores;

internal sealed class UploadStoreCoverEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/stores/cover", async (
            IFormFile file,
            ISender sender,
            CancellationToken ct) =>
        {
            using var stream = file.OpenReadStream();

            var command = new UploadStoreCoverCommand(
                stream, file.FileName, file.ContentType, file.Length);

            var result = await sender.Send(command, ct);

            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("UploadStoreCover")
        .WithTags("Store Cover")
        .RequireAuthorization()
        .DisableAntiforgery()
        .Accepts<IFormFile>("multipart/form-data")
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class DeleteStoreCoverEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/v1/stores/cover", async (
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new DeleteStoreCoverCommand(), ct);

            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("DeleteStoreCover")
        .WithTags("Store Cover")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
