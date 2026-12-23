using DataArc.Orchestrator;
using Microsoft.Extensions.DependencyInjection;

using Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Ports;

using Demo.Application.Features.Identity.UseCases.UserImports.Ports;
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
                //orchestrators.Add<UserResolutionOrchestrator>();
            });

            // Auth Orchestration Port & Adapters
            services.AddScoped<IUserImportsOrchestrationPort, UserImportsOrchestrationAdapter>();
            //services.AddScoped<IEmployeeOnboardingOrchestrationPort, EmployeeOnboardingOrchestrationAdapter>();


            return services;
        }
    }
}