using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Demo.Infrastructure.Finance;
using Demo.Orchestration.Finance;

namespace Demo.Modules.Finance
{
    public static class FinanceModuleRegistration
    {
        public static IServiceCollection AddFinanceModule(this IServiceCollection services, ConfigurationManager configurationManager)
        {
            // Operations features

            // Operations Infrastructure
            services.AddFinanceInfrastructure(configurationManager);

            // Operations Orchestration
            services.AddFinanceOrchestration();

            return services;
        }
    }
}