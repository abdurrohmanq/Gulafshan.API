using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Inquiries.Commands.DeleteInquiryMedia;
using Gulafshan.Application.Features.Inquiries.Commands.UploadInquiryMedia;
using MediatR;

namespace Gulafshan.API.Endpoints.Inquiries;

internal sealed class UploadInquiryMediaEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/inquiry-messages/{messageId:guid}/media", async (
            Guid messageId,
            IFormFile file,
            ISender sender,
            CancellationToken ct) =>
        {
            using var stream = file.OpenReadStream();

            var command = new UploadInquiryMediaCommand(
                messageId,
                stream,
                file.FileName,
                file.ContentType,
                file.Length);

            var result = await sender.Send(command, ct);

            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Created(
                    $"/api/v1/inquiry-messages/{messageId}/media/{result.Value.MediaId}",
                    result.Value);
        })
        .WithName("UploadInquiryMedia")
        .WithTags("Inquiry Media")
        .RequireAuthorization()
        .DisableAntiforgery()
        .Accepts<IFormFile>("multipart/form-data")
        .Produces<UploadInquiryMediaResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class DeleteInquiryMediaEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/v1/inquiry-messages/{messageId:guid}/media/{mediaId:guid}", async (
            Guid messageId,
            Guid mediaId,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new DeleteInquiryMediaCommand(messageId, mediaId), ct);

            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("DeleteInquiryMedia")
        .WithTags("Inquiry Media")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}
