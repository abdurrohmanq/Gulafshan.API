using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Notifications.Commands.MarkAllAsRead;
using Gulafshan.Application.Features.Notifications.Commands.MarkAsRead;
using Gulafshan.Application.Features.Notifications.Queries.GetMyNotifications;
using Gulafshan.Application.Features.Notifications.Queries.GetUnreadCount;
using MediatR;

namespace Gulafshan.API.Endpoints.Notifications;

internal sealed class GetMyNotificationsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/notifications", async (
            int? page,
            int? pageSize,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new GetMyNotificationsQuery(page ?? 1, pageSize ?? 20), ct);
            return result.IsError ? result.Errors.ToProblemDetails() : Results.Ok(result.Value);
        })
        .WithName("GetMyNotifications")
        .WithTags("Notifications")
        .RequireAuthorization()
        .Produces<IReadOnlyList<NotificationResponse>>(StatusCodes.Status200OK);
    }
}

internal sealed class GetUnreadNotificationCountEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/notifications/unread-count", async (
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new GetUnreadCountQuery(), ct);
            return result.IsError ? result.Errors.ToProblemDetails() : Results.Ok(result.Value);
        })
        .WithName("GetUnreadNotificationCount")
        .WithTags("Notifications")
        .RequireAuthorization()
        .Produces<int>(StatusCodes.Status200OK);
    }
}

internal sealed class MarkNotificationAsReadEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/notifications/{id:guid}/read", async (
            Guid id,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new MarkNotificationAsReadCommand(id), ct);
            return result.IsError ? result.Errors.ToProblemDetails() : Results.NoContent();
        })
        .WithName("MarkNotificationAsRead")
        .WithTags("Notifications")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class MarkAllNotificationsAsReadEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/notifications/read-all", async (
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new MarkAllNotificationsAsReadCommand(), ct);
            return result.IsError ? result.Errors.ToProblemDetails() : Results.NoContent();
        })
        .WithName("MarkAllNotificationsAsRead")
        .WithTags("Notifications")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent);
    }
}
