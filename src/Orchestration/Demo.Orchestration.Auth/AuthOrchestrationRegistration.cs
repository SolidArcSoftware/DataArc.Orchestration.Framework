using DataArc.Orchestrator;
using Microsoft.Extensions.DependencyInjection;

using Demo.Orchestration.Auth.UseCases.UserImports.Adapters;
using Demo.Orchestration.Auth.UseCases.UserImports.Orchestrators;

using Demo.Application.Features.Auth.UseCases.UserImports.Ports;

namespace Demo.Orchestration.Auth
{
    public static class AuthOrchestrationRegistration
    {
        public static IServiceCollection AddAuthOrchestration(this IServiceCollection services)
        {
            // Auth Orchestration Port & Adapters
            services.AddDataArcOrchestrator(orchestrators => {
                orchestrators.Add<ImportUsersDataOrchestrator>();
            });

            services.AddScoped<IAuthOrchestrationPort, AuthOrchestrationAdapter>();

            return services;
        }
    }
}