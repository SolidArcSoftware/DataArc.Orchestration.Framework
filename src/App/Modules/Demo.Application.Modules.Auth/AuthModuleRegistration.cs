using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Demo.Persistence.Auth;
using Demo.Orchestration.Auth;
using Demo.Application.Features.Auth;

namespace Demo.Application.Modules.Auth
{
    public static class AuthModuleRegistration
    {
        public static IServiceCollection AddIdentityModule(this IServiceCollection services, ConfigurationManager configurationManager)
        {
            services.AddAuthPersistence(configurationManager);
            services.AddAuthOrchestration();
            services.AddAuthFeatures();

            return services;
        }
    }
}