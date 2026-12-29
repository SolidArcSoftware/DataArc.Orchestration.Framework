using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Demo.Application.Features.Identity;
using Demo.Infrastructure.Identity;
using Demo.Orchestration.Identity;

namespace Demo.Modules.Identity
{
    public static class IdentityModuleRegistration
    {
        public static IServiceCollection AddIdentityModule(
            this IServiceCollection services,
            ConfigurationManager configurationManager)
        {
            // Identity Features
            services.AddIdentityFeatures();
            // Identity Infrastructure
            services.AddIdentityInfrastructure(configurationManager);
            // Identity Orchestration
            services.AddIdentityOrchestration();

            return services;
        }
    }
}