using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Demo.Application.Features.HR;
using Demo.Orchestration.HR;
using Demo.Infrastructure.HR;

namespace Demo.Modules.HR
{
    public static class HRModuleRegistration
    {
        public static IServiceCollection AddHRModule(this IServiceCollection services, ConfigurationManager configurationManager)
        {
            // HR Use Cases Features
            services.AddHRFeatures();

            // HR Use Cases Orchestration
            services.AddHROrchestration();

            // HR Infrastructure
            services.AddHRInfrastructure(configurationManager);

            return services;
        }
    }
}