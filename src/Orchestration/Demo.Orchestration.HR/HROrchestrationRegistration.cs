using DataArc.Observer;
using DataArc.Orchestrator;
using Microsoft.Extensions.DependencyInjection;

using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Ports;
using Demo.Orchestration.HR.UseCases.EmployeeOnboarding.Adapters;
using Demo.Orchestration.HR.UseCases.EmployeeOnboarding.Messaging;
using Demo.Orchestration.HR.UseCases.EmployeeOnboarding.Observability;
using Demo.Orchestration.HR.UseCases.EmployeeOnboarding.Orchestrators;


namespace Demo.Orchestration.HR
{
    public static class HROrchestrationRegistration
    {
        public static IServiceCollection AddHROrchestration(this IServiceCollection services)
        {
            // HR Employee Onboarding Use Case Orchestration
            services.AddScoped<IEmployeeOnboardingOrchestrationPort, EmployeeOnboardingAdapter>();
            services.AddHostedService<EmployeeOnboardingResponseListener>();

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

            // HR ... Next Use Case Port & Adapters

            return services;
        }
    }
}