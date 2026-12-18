using Microsoft.Extensions.DependencyInjection;

using DataArc.Orchestrator;
using Demo.Orchestration.Identity.Orchestrators;

namespace Demo.Orchestration.Identity
{
    public static class AuthOrchestrationRegistration
    {
        public static IServiceCollection AddAuthOrchestration(this IServiceCollection services)
        {
            services.AddDataArcOrchestrator(orchestrators => {
                orchestrators.Add<ImportUsersDataOrchestrator>();
                orchestrators.Add<UserResolutionOrchestrator>();
            });

            return services;
        }
    }
}