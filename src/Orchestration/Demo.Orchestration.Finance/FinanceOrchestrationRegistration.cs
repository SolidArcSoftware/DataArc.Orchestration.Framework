using DataArc.Orchestrator.AzureServiceBus;
using Microsoft.Extensions.DependencyInjection;

using Demo.Orchestration.Finance.UseCases.EmployeeOnboarding.Orchestrators;

namespace Demo.Orchestration.Finance
{
    public static class FinanceOrchestrationRegistration
    {
        public static IServiceCollection AddFinanceOrchestration(this IServiceCollection services)
        {
            services.AddDataArcAzureServiceBusOrchestrator(orchestrators =>
            {
                orchestrators.Add<PayrollRecordResolutionOrchestrator>(
                    "payroll-resolution-requested",
                    "finance");
            });

            return services;
        }
    }
}