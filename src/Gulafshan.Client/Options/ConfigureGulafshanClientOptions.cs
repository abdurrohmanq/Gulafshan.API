using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Gulafshan.Client.Options
{
    public class ConfigureGulafshanClientOptions : IConfigureOptions<GulafshanClientOptions>
    {
        private readonly IConfiguration _configuration;

        public ConfigureGulafshanClientOptions(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void Configure(GulafshanClientOptions options)
        {
            options.Url = _configuration.GetSection("GulafshanApi").Value;
        }
    }
}
