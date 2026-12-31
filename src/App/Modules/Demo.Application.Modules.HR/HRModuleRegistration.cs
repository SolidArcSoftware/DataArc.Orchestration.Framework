using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Demo.Persistence.Modules.HR;
using Demo.Orchestration.HR;
using Demo.Application.Features.HR;

namespace Demo.Application.Modules.HR
{
    public static class HRModuleRegistration
    {
        public static IServiceCollection AddHRModule(this IServiceCollection services, ConfigurationManager configurationManager)
        {
            services.AddHrPersistence(configurationManager);
            services.AddHROrchestration();
            services.AddHRFeatures();

            return services;
        }
    }
}