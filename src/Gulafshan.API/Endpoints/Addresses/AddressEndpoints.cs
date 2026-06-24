using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Addresses.Commands.CreateAddress;
using Gulafshan.Application.Features.Addresses.Commands.DeleteAddress;
using Gulafshan.Application.Features.Addresses.Commands.SetDefaultAddress;
using Gulafshan.Application.Features.Addresses.Commands.UpdateAddress;
using Gulafshan.Application.Features.Addresses.Queries.GetCustomerAddresses;
using Gulafshan.Application.Features.Addresses.Queries.Models;
using MediatR;

namespace Gulafshan.API.Endpoints.Addresses;

internal sealed class GetCustomerAddressesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/addresses", async (ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetCustomerAddressesQuery(), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetCustomerAddresses")
        .WithTags("Addresses")
        .RequireAuthorization()
        .Produces<IReadOnlyList<AddressModel>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class CreateAddressEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/addresses", async (
            CreateAddressCommand command,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Created($"/api/v1/addresses/{result.Value}", result.Value);
        })
        .WithName("CreateAddress")
        .WithTags("Addresses")
        .RequireAuthorization()
        .Produces<Guid>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class UpdateAddressEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/addresses/{id:guid}", async (
            Guid id,
            UpdateAddressRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var command = new UpdateAddressCommand(
                id, request.Label, request.CityId, request.District, request.Street,
                request.HouseNumber, request.Entrance, request.Floor, request.Flat,
                request.Doorphone, request.ReferencePoint, request.Latitude, request.Longitude);

            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("UpdateAddress")
        .WithTags("Addresses")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class DeleteAddressEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/v1/addresses/{id:guid}", async (
            Guid id,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new DeleteAddressCommand(id), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("DeleteAddress")
        .WithTags("Addresses")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class SetDefaultAddressEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/addresses/{id:guid}/default", async (
            Guid id,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new SetDefaultAddressCommand(id), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("SetDefaultAddress")
        .WithTags("Addresses")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed record UpdateAddressRequest(
    string Label,
    Guid CityId,
    string District,
    string Street,
    string HouseNumber,
    string? Entrance,
    string? Floor,
    string? Flat,
    string? Doorphone,
    string? ReferencePoint,
    double? Latitude,
    double? Longitude);
