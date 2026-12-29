using DataArc.Orchestrator;
using DataArc.Orchestrator.AzureServiceBus;
using Microsoft.Extensions.DependencyInjection;

using Demo.Application.Features.Identity.UseCases.UserImports.Ports;
using Demo.Orchestration.Identity.UseCases.EmployeeOnboarding.Orchestrators;

using Demo.Orchestration.Identity.UseCases.UserImports.Adapters;
using Demo.Orchestration.Identity.UseCases.UserImports.Orchestrators;

namespace Demo.Orchestration.Identity
{
    public static class IdentityOrchestrationRegistration
    {
        public static IServiceCollection AddIdentityOrchestration(this IServiceCollection services)
        {
            services.AddDataArcOrchestrator(orchestrators => {
                orchestrators.Add<ImportUsersDataOrchestrator>();
            });

            // Auth Orchestration Port & Adapters
            services.AddScoped<IUserImportsOrchestrationPort, UserImportsOrchestrationAdapter>();

            services.AddDataArcAzureServiceBusOrchestrator(orchestrators =>
            {
                orchestrators.Add<UserResolutionOrchestrator>(
                    "user-resolution-requested",
                    "identity");
            });

            return services;
        }
    }
}