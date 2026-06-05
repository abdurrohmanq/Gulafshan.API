using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Stores.Commands.DeleteStoreLogo;
using Gulafshan.Application.Features.Stores.Commands.UploadStoreLogo;
using MediatR;

namespace Gulafshan.API.Endpoints.Stores;

internal sealed class UploadStoreLogoEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/stores/logo", async (
            IFormFile file,
            ISender sender,
            CancellationToken ct) =>
        {
            using var stream = file.OpenReadStream();

            var command = new UploadStoreLogoCommand(
                stream,
                file.FileName,
                file.ContentType,
                file.Length);

            var result = await sender.Send(command, ct);

            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Created($"/api/v1/stores/logo", result.Value);
        })
        .WithName("UploadStoreLogo")
        .WithTags("Store Logo")
        .RequireAuthorization()
        .DisableAntiforgery()
        .Accepts<IFormFile>("multipart/form-data")
        .Produces<UploadStoreLogoResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class DeleteStoreLogoEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/v1/stores/logo", async (
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new DeleteStoreLogoCommand(), ct);

            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("DeleteStoreLogo")
        .WithTags("Store Logo")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}
