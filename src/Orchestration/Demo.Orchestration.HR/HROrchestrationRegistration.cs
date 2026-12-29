using DataArc.Observer;
using DataArc.Orchestrator;
using DataArc.Orchestrator.AzureServiceBus;

using Microsoft.Extensions.DependencyInjection;

using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Ports;
using Demo.Orchestration.HR.UseCases.EmployeeOnboarding.Adapters;

using Demo.Orchestration.HR.UseCases.EmployeeOnboarding.Observability;
using Demo.Orchestration.HR.UseCases.EmployeeOnboarding.Orchestrators;

namespace Demo.Orchestration.HR
{
    public static class HROrchestrationRegistration
    {
        public static IServiceCollection AddHROrchestration(this IServiceCollection services)
        {
            services.AddScoped<IEmployeeOnboardingOrchestrationPort, EmployeeOnboardingAdapter>();

            services.AddDataArcOrchestrator(orchestrators =>
            {
                orchestrators.Add<EmployeeOnboardingPreparationOrchestrator>();
                orchestrators.Add<EmployeeOnboardingOrchestrator>();
            });

            services.AddDataArcObserver(observers =>
            {
                observers.Add<EmployeeOnboardingRejectedEventObserver>();
                observers.Add<EmployeeOnboardingAcceptedEventObserver>();
            });

            services.AddDataArcAzureServiceBusOrchestrator(orchestrators =>
            {
                orchestrators.Add<EmployeeResolutionOrchestrator>(
                    "employee-resolution-requested",
                    "hr");
            });

            return services;
        }
    }
}