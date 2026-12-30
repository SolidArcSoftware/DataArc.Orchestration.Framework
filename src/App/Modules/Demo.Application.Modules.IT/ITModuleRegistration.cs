using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Demo.Persistence.IT;

namespace Demo.Application.Modules.IT
{
    public static class ITModuleRegistration
    {
        public static IServiceCollection AddItModule(this IServiceCollection services, ConfigurationManager configurationManager)
        {
            services.AddITPersistence(configurationManager);

            return services;
        }
    }
}