using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Gulafshan.Infrastructure.Persistence.Seeders;

internal sealed class DatabaseInitializer(
    IServiceProvider services,
    IHostEnvironment environment,
    ILogger<DatabaseInitializer> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
        var categorySeeder = scope.ServiceProvider.GetRequiredService<CategorySeeder>();
        var categoryAttributeSeeder = scope.ServiceProvider.GetRequiredService<CategoryAttributeSeeder>();

        try
        {
            // MigrateAsync databazani ham yaratadi (mavjud bo'lmasa)
            await db.Database.MigrateAsync(cancellationToken);
            logger.LogInformation("Migration muvaffaqiyatli bajarildi");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Migration bajarishda xato — seed o'tkazib yuborildi");
            return;
        }

        await seeder.SeedAsync(cancellationToken);
        await categorySeeder.SeedAsync(cancellationToken);
        await categoryAttributeSeeder.SeedAsync(cancellationToken);

        // DEV-only: allaqachon seed qilingan kategoriyalarga fiskal MXIK'ni to'ldiradi.
        // Prod'da shart emas — u yerda baza yangi seed bilan to'g'ri qiymatlarni oladi.
        if (environment.IsDevelopment())
        {
            var fiscalBackfill = scope.ServiceProvider.GetRequiredService<CategoryFiscalBackfill>();
            await fiscalBackfill.RunAsync(cancellationToken);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
