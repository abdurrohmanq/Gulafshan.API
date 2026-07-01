using Gulafshan.Domain.Enums;
using Gulafshan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Gulafshan.Infrastructure.BackgroundServices;

/// <summary>
/// Hold davri tugagan (AvailableAtUtc o'tgan) Held daromadlarni Available ga o'tkazadi —
/// refund oynasi yopiladi, payout ga tayyor bo'ladi. Har soatda ishlaydi.
/// BackgroundService singleton, DbContext scoped → IServiceScopeFactory bilan scope yaratiladi.
/// </summary>
internal sealed class EarningReleaseWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<EarningReleaseWorker> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromHours(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ReleaseDueEarningsAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "EarningReleaseWorker xatosi");
            }

            try
            {
                await Task.Delay(Interval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task ReleaseDueEarningsAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var now = DateTime.UtcNow;
        var due = await db.SellerEarnings
            .Where(e => e.Status == EarningStatus.Held && e.AvailableAtUtc <= now)
            .ToListAsync(cancellationToken);

        if (due.Count == 0)
            return;

        foreach (var earning in due)
            earning.Release();

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("{Count} ta daromad Available bo'ldi", due.Count);
    }
}
