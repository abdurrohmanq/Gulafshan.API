using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Banners.Commands.CreateBanner;
using Gulafshan.Application.Features.Banners.Commands.DeleteBanner;
using Gulafshan.Application.Features.Banners.Commands.UpdateBanner;
using Gulafshan.Application.Features.Banners.Commands.UploadBannerImage;
using Gulafshan.Application.Features.Banners.Queries.GetActiveBanners;
using Gulafshan.Application.Features.Banners.Queries.GetBanners;
using MediatR;

namespace Gulafshan.API.Endpoints.Banners;

internal sealed class GetActiveBannersEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/banners/active", async (ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetActiveBannersQuery(), ct);
            return result.IsError ? result.Errors.ToProblemDetails() : Results.Ok(result.Value);
        })
        .WithName("GetActiveBanners").WithTags("Banners");
    }
}

internal sealed class GetBannersEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/banners", async (ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetBannersQuery(), ct);
            return result.IsError ? result.Errors.ToProblemDetails() : Results.Ok(result.Value);
        })
        .WithName("GetBanners").WithTags("Banners")
        .RequireAuthorization(policy => policy.RequireRole("Admin", "SuperAdmin"));
    }
}

internal sealed class CreateBannerEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/banners", async (
            CreateBannerCommand command, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Created($"/api/v1/banners/{result.Value}", result.Value);
        })
        .WithName("CreateBanner").WithTags("Banners")
        .RequireAuthorization(policy => policy.RequireRole("Admin", "SuperAdmin"))
        .Produces(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class UploadBannerImageEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/banners/{id:guid}/image", async (
            Guid id, IFormFile file, ISender sender, CancellationToken ct) =>
        {
            using var stream = file.OpenReadStream();
            var command = new UploadBannerImageCommand(id, stream, file.FileName, file.ContentType, file.Length);
            var result = await sender.Send(command, ct);
            return result.IsError ? result.Errors.ToProblemDetails() : Results.NoContent();
        })
        .WithName("UploadBannerImage").WithTags("Banners")
        .RequireAuthorization(policy => policy.RequireRole("Admin", "SuperAdmin"))
        .DisableAntiforgery()
        .Accepts<IFormFile>("multipart/form-data")
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class UpdateBannerEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/banners/{id:guid}", async (
            Guid id, UpdateBannerRequest body, ISender sender, CancellationToken ct) =>
        {
            var command = new UpdateBannerCommand(id, body.CategoryId, body.Title, body.IsActive, body.SortOrder);
            var result = await sender.Send(command, ct);
            return result.IsError ? result.Errors.ToProblemDetails() : Results.NoContent();
        })
        .WithName("UpdateBanner").WithTags("Banners")
        .RequireAuthorization(policy => policy.RequireRole("Admin", "SuperAdmin"))
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class DeleteBannerEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/v1/banners/{id:guid}", async (
            Guid id, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new DeleteBannerCommand(id), ct);
            return result.IsError ? result.Errors.ToProblemDetails() : Results.NoContent();
        })
        .WithName("DeleteBanner").WithTags("Banners")
        .RequireAuthorization(policy => policy.RequireRole("Admin", "SuperAdmin"))
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed record UpdateBannerRequest(Guid CategoryId, string? Title, bool IsActive, int SortOrder);
