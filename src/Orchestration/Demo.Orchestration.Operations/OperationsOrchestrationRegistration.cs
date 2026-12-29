using DataArc.Orchestrator.AzureServiceBus;
using Microsoft.Extensions.DependencyInjection;

using Demo.Orchestration.Operations.UseCases.EmployeeOnboarding.Orchestrators;

namespace Demo.Orchestration.Operations
{
    public static class OperationsOrchestrationRegistration
    {
        public static IServiceCollection AddOperationsOrchestration(this IServiceCollection services)
        {
            services.AddDataArcAzureServiceBusOrchestrator(orchestrators =>
            {
                orchestrators.Add<OnboardingTaskResolutionOrchestrator>(
                    "onboarding-task-resolution-requested",
                    "operations");
            });

            return services;
        }
    }
}