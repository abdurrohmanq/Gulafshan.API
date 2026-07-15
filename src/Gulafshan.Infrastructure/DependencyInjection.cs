using System.Net.Http.Headers;
using System.Text;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Common.Payme;
using Gulafshan.Infrastructure.Notifications;
using Gulafshan.Infrastructure.Outbox;
using Gulafshan.Infrastructure.Persistence;
using Gulafshan.Infrastructure.Persistence.Interceptors;
using Gulafshan.Infrastructure.Persistence.Seeders;
using Gulafshan.Infrastructure.Search;
using Gulafshan.Infrastructure.Settings;
using Gulafshan.Infrastructure.Storage;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.SignalR;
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
            .AddStorage(configuration)
            .AddSearch(configuration)
            .AddGeocoding(configuration)
            .AddReports()
            .AddNotifications(configuration)
            .AddPayments()
            .AddPayme(configuration)
            .AddJwtAuthentication(configuration);

        return services;
    }

    private static IServiceCollection AddPayments(this IServiceCollection services)
    {
        // Hold davri tugagan daromadlarni Available ga o'tkazuvchi fon xizmati.
        services.AddHostedService<BackgroundServices.EarningReleaseWorker>();
        return services;
    }

    private static IServiceCollection AddPayme(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(PaymeSettings.SectionName);
        services.Configure<PaymeSettings>(section);
        services.AddScoped<IPaymeCheckoutService, Payme.PaymeCheckoutService>();
        services.AddScoped<IPaymeMerchantService, Payme.PaymeMerchantService>();
        services.AddScoped<IPaymeReceiptsService, Payme.PaymeReceiptsService>();

        // Refund provayderi: Payme kassa kaliti sozlangan bo'lsa — haqiqiy receipts.cancel;
        // aks holda simulyatsiya (Development'da success, Production'da xato — soxta refund yo'q).
        if (!string.IsNullOrWhiteSpace(section["CashboxKey"]))
            services.AddScoped<IPaymentProvider, Payments.PaymeRefundProvider>();
        else
            services.AddScoped<IPaymentProvider, Payments.SimulatedPaymentProvider>();

        return services;
    }

    private static IServiceCollection AddNotifications(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSignalR();
        services.AddMemoryCache(); // admin id'lari keshi (AdminQueryService)

        // Channel — singleton (producer/consumer holatini saqlaydi).
        services.AddSingleton<ChannelNotificationDispatcher>();
        services.AddSingleton<INotificationDispatcher>(
            sp => sp.GetRequiredService<ChannelNotificationDispatcher>());
        services.AddHostedService<NotificationDispatchWorker>();

        // SignalR ulanishni JWT user id'siga bog'laydi.
        services.AddSingleton<IUserIdProvider, UserIdProvider>();

        // Notification yaratish — scoped (DbContext ishlatadi).
        services.AddScoped<INotificationService, NotificationService>();

        // Admin id'lari Identity'dan — base URL = Jwt:Authority (token bergan xizmat).
        var identityUrl = configuration[$"{JwtSettings.SectionName}:Authority"]
            ?? throw new InvalidOperationException("Jwt:Authority (Identity URL) sozlanmagan.");
        services.AddHttpClient<IAdminQueryService, AdminQueryService>(client =>
            client.BaseAddress = new Uri(identityUrl));

        return services;
    }

    private static IServiceCollection AddGeocoding(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<YandexSettings>(configuration.GetSection(YandexSettings.SectionName));
        services.AddHttpClient<IGeocodingService, Geocoding.YandexGeocodingService>();

        return services;
    }

    private static IServiceCollection AddReports(this IServiceCollection services)
    {
        // Reportlar — alohida o'qish-optimal moduli (CQRS handler'lardan tashqarida).
        services.AddScoped<Application.Reports.Dashboard.IDashboardReport, Reports.DashboardReport>();

        return services;
    }

    private static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton<OutboxSignal>();
        services.AddSingleton<ConvertDomainEventsToOutboxInterceptor>();
        services.AddScoped<AuditableEntityInterceptor>();

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
            options
                .UseNpgsql(
                    configuration.GetConnectionString("DefaultConnection"),
                    o => o.UseNetTopologySuite())
                .AddInterceptors(
                    sp.GetRequiredService<AuditableEntityInterceptor>(),
                    sp.GetRequiredService<ConvertDomainEventsToOutboxInterceptor>()));

        services.AddScoped<IApplicationDbContext>(sp =>
            sp.GetRequiredService<ApplicationDbContext>());

        services.AddScoped<DataSeeder>();
        services.AddScoped<CategorySeeder>();
        services.AddScoped<CategoryAttributeSeeder>();
        services.AddScoped<CategoryFiscalBackfill>();
        services.AddHostedService<DatabaseInitializer>();

        return services;
    }

    private static IServiceCollection AddSearch(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = configuration
            .GetSection(ElasticsearchSettings.SectionName)
            .Get<ElasticsearchSettings>() ?? new ElasticsearchSettings();

        services.Configure<ElasticsearchSettings>(
            configuration.GetSection(ElasticsearchSettings.SectionName));

        services.AddHttpClient(ElasticConstants.HttpClientName, client =>
        {
            client.BaseAddress = new Uri(settings.Uri);

            if (!string.IsNullOrWhiteSpace(settings.Username))
            {
                var token = Convert.ToBase64String(
                    Encoding.UTF8.GetBytes($"{settings.Username}:{settings.Password}"));
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Basic", token);
            }
        });

        services.AddScoped<IProductIndexer, ElasticProductIndexer>();
        services.AddScoped<IProductSearchService, ElasticProductSearchService>();
        services.AddScoped<IProductSearchAdmin, ProductSearchAdmin>();

        services.AddHostedService<ProductSearchIndexInitializer>();
        services.AddHostedService<OutboxProcessor>();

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

    private static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtSettings = configuration
            .GetSection(JwtSettings.SectionName)
            .Get<JwtSettings>()!;

        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                // Authority triggers automatic OIDC discovery:
                //   1. Fetches {Authority}/.well-known/openid-configuration
                //   2. Reads jwks_uri from the discovery document
                //   3. Downloads the RSA public key and caches it
                //   4. Re-fetches the key automatically on rotation (MetadataAddress refresh)
                // No shared secret — private key never leaves the Identity service.
                options.Authority = jwtSettings.Authority;
                options.Audience = jwtSettings.Audience;
                options.RequireHttpsMetadata = jwtSettings.RequireHttpsMetadata;
                options.TokenValidationParameters.ClockSkew = TimeSpan.Zero;

                // SignalR WebSocket header qo'sha olmaydi — token query string'dan olinadi.
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        if (!string.IsNullOrEmpty(accessToken) &&
                            context.HttpContext.Request.Path.StartsWithSegments("/hubs"))
                        {
                            context.Token = accessToken;
                        }
                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthorization();

        return services;
    }
}
