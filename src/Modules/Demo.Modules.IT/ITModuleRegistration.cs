using Demo.Persistence.IT;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Demo.Modules.IT
{
    public static class ITModuleRegistration
    {
        public static IServiceCollection AddITModule(this IServiceCollection services, ConfigurationManager configurationManager)
        {
            // IT Persistence
            services.AddITPersistence(configurationManager);
            return services;
        }
    }
}