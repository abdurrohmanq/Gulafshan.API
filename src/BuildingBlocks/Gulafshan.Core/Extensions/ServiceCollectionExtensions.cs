using Gulafshan.Core.WorkContexts;
using Microsoft.Extensions.DependencyInjection;

namespace Gulafshan.Core.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGulafashanCore(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<IUserResolver, UserResolver>();
        services.AddScoped<IWorkContext, WorkContext>();

        return services;
    }
}
