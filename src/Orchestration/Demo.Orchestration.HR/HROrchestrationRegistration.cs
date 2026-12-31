using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using DataArc.Observer;
using DataArc.Orchestrator;

using Demo.Orchestration.HR.Orchestrators;
using Demo.Orchestration.HR.UseCases.EmployeeOnboarding.Observers;

using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Ports;
using Demo.Orchestration.HR.Adapters;

namespace Demo.Orchestration.HR
{
    public static class HROrchestrationRegistration
    {
        public static IServiceCollection AddHROrchestration(this IServiceCollection services)
        {
            // HR Orchestration Port & Adapters
            services.AddDataArcOrchestrator(orchestrators =>
            {
                orchestrators.Add<PrepareEmployeeOnboardingOrchestrator>();
                orchestrators.Add<OnboardEmployeeOrchestrator>();
            });

            services.TryAddScoped<IHROrchestrationPort, HROrchestrationAdapter>();

            services.AddDataArcObserver(observers => 
            {
                observers.Add<OnboardEmployeeRejectedEventObserver>();
                observers.Add<OnboardEmployeeAcceptedEventObserver>();
            });

            return services;
        }
    }
}