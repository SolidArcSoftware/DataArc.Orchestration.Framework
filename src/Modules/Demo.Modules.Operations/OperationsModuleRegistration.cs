using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Demo.Infrastructure.Operations;
using Demo.Orchestration.Operations;

namespace Demo.Modules.Operations
{
    public static class OperationsModuleRegistration
    {
        public static IServiceCollection AddOperationsModule(this IServiceCollection services, ConfigurationManager configurationManager)
        {
            // Operations features

            // Operations Infrastructure
            services.AddOperationsInfrastructure(configurationManager);

            // Operations Orchestration
            services.AddOperationsOrchestration();

            return services;
        }
    }
}