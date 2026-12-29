using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Demo.Infrastructure.IT;
using Demo.Orchestration.IT;

namespace Demo.Modules.IT
{
    public static class ITModuleRegistration
    {
        public static IServiceCollection AddITModule(this IServiceCollection services, ConfigurationManager configurationManager)
        {
            // IT Features

            // IT Infrastructure
            services.AddITInfrastructure(configurationManager);

            // IT Orchestration
            services.AddITOrchestration();

            return services;
        }
    }
}