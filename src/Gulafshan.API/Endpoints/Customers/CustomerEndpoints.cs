using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Customers.Commands.CreateCustomer;
using Gulafshan.Application.Features.Customers.Commands.DeleteCustomer;
using Gulafshan.Application.Features.Customers.Commands.UpdateCustomer;
using Gulafshan.Application.Features.Customers.Queries.GetCustomerById;
using Gulafshan.Application.Features.Customers.Queries.GetCustomers;
using MediatR;

namespace Gulafshan.API.Endpoints.Customers;

internal sealed class CreateCustomerEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/customers", async (
            CreateCustomerCommand command,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Created($"/api/v1/customers/{result.Value.Id}", result.Value);
        })
        .WithName("CreateCustomer")
        .WithTags("Customers")
        .RequireAuthorization()
        .Produces<CreateCustomerCommand>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status409Conflict)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class GetCustomerByIdEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/customers/{id:guid}", async (
            Guid id,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new GetCustomerByIdQuery(id), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetCustomerById")
        .WithTags("Customers")
        .RequireAuthorization()
        .Produces<GetCustomerByIdQuery>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class GetCustomersEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/customers", async (
            string? search,
            int pageNumber,
            int pageSize,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new GetCustomersQuery(search, pageNumber, pageSize), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetCustomers")
        .WithTags("Customers")
        .RequireAuthorization()
        .Produces<GetCustomersQuery>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class UpdateCustomerEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/customers/{id:guid}", async (
            Guid id,
            UpdateCustomerRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var command = new UpdateCustomerCommand(id, request.FirstName, request.LastName, request.MiddleName);
            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("UpdateCustomer")
        .WithTags("Customers")
        .RequireAuthorization()
        .Produces<UpdateCustomerCommand>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class DeleteCustomerEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/v1/customers/{id:guid}", async (
            Guid id,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new DeleteCustomerCommand(id), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("DeleteCustomer")
        .WithTags("Customers")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed record UpdateCustomerRequest(string FirstName, string LastName, string? MiddleName);
