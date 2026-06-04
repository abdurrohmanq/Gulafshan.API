using Gulafshan.API.Endpoints;
using System.Reflection;

namespace Gulafshan.API.Extensions;

public static class EndpointExtensions
{
    public static IServiceCollection AddEndpoints(this IServiceCollection services)
    {
        var endpoints = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false }
                        && t.IsAssignableTo(typeof(IEndpoint)))
            .Select(t => (IEndpoint)Activator.CreateInstance(t)!)
            .ToList();

        services.AddSingleton<IReadOnlyList<IEndpoint>>(endpoints);
        return services;
    }

    public static WebApplication MapEndpoints(this WebApplication app)
    {
        var endpoints = app.Services.GetRequiredService<IReadOnlyList<IEndpoint>>();
        foreach (var endpoint in endpoints)
            endpoint.MapEndpoint(app);
        return app;
    }
}
