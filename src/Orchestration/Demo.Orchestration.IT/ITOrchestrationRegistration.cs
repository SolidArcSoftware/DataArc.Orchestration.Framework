using DataArc.Orchestrator.AzureServiceBus;
using Microsoft.Extensions.DependencyInjection;

using Demo.Orchestration.Identity.UseCases.EmployeeOnboarding.Orchestrators;

namespace Demo.Orchestration.IT
{
    public static class ITOrchestrationRegistration
    {
        public static IServiceCollection AddITOrchestration(this IServiceCollection services)
        {
            services.AddDataArcAzureServiceBusOrchestrator(orchestrators =>
            {
                orchestrators.Add<AccessRequestResolutionOrchestrator>(
                    "access-resolution-requested",
                    "it");
            });

            return services;
        }
    }
}