using Gulafshan.Application.Reports.Dashboard;

namespace Gulafshan.API.Endpoints.Reports;

/// <summary>
/// Admin dashboard hisoboti. Reportlar CQRS/MediatR'dan ajralib turadi — endpoint
/// to'g'ridan-to'g'ri report kontraktini (IDashboardReport) chaqiradi.
/// </summary>
internal sealed class DashboardReportEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/reports/dashboard", async (
            IDashboardReport report,
            CancellationToken ct,
            DashboardPeriod period = DashboardPeriod.Month) =>
        {
            var result = await report.GenerateAsync(period, ct);
            return Results.Ok(result);
        })
        .WithName("DashboardReport")
        .WithTags("Reports")
        .RequireAuthorization(policy => policy.RequireRole("Admin", "SuperAdmin"))
        .Produces<DashboardReportModel>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}
