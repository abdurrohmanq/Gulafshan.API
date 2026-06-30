namespace Gulafshan.Application.Reports.Dashboard;

/// <summary>
/// Admin dashboard hisobotini tayyorlaydi. Reportlar CQRS handler'laridan ajralib turadi:
/// Application kontraktni belgilaydi, Infrastructure uni optimal (agregat) so'rovlar bilan
/// bajaradi. Implementatsiya admin huquqini tekshirmaydi — endpoint himoyalaydi.
/// </summary>
public interface IDashboardReport
{
    Task<DashboardReportModel> GenerateAsync(DashboardPeriod period, CancellationToken cancellationToken);
}
