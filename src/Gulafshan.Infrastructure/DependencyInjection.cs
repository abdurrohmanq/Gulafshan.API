using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Infrastructure.Persistence;
using Gulafshan.Infrastructure.Persistence.Seeders;
using Gulafshan.Infrastructure.Settings;
using Gulafshan.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Minio;

namespace Gulafshan.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddPersistence(configuration)
            .AddStorage(configuration);

        return services;
    }

    private static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                o => o.UseNetTopologySuite()));

        services.AddScoped<IApplicationDbContext>(sp =>
            sp.GetRequiredService<ApplicationDbContext>());

        services.AddScoped<DataSeeder>();
        services.AddHostedService<DatabaseInitializer>();

        return services;
    }

    private static IServiceCollection AddStorage(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var storageSettings = configuration
            .GetSection(StorageSettings.SectionName)
            .Get<StorageSettings>()!;

        services.Configure<StorageSettings>(
            configuration.GetSection(StorageSettings.SectionName));

        services.AddSingleton<IMinioClient>(_ =>
            new MinioClient()
                .WithEndpoint(storageSettings.Endpoint)
                .WithCredentials(storageSettings.AccessKey, storageSettings.SecretKey)
                .WithSSL(storageSettings.UseSSL)
                .Build());

        services.AddScoped<IStorageService, MinioStorageService>();
        services.AddHostedService<StorageInitializer>();

        return services;
    }
}
