using Gulafshan.Client.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Gulafshan.Client.Extensions
{
    public static class ConfigurationExtentions
    {
        public static IServiceCollection AddGulafshanClient(this IServiceCollection services, Action<GulafshanClientOptions> configureOptions = null)
        {
            if (configureOptions == null)
                services.ConfigureOptions<ConfigureGulafshanClientOptions>();
            else
                services.Configure(configureOptions);

            services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<GulafshanClientOptions>, GulafshanClientOptionsValidator>());

            services.AddTransient<AuthenticationDelegatingHandler>();

            services.AddHttpClient<IGulafshanClient, GulafshanClient>((provider, config) =>
            {
                var options = provider.GetRequiredService<IOptions<GulafshanClientOptions>>();
                config.BaseAddress = new Uri(options.Value.Url);

            }).AddHttpMessageHandler<AuthenticationDelegatingHandler>();

            return services;
        }
    }
}
