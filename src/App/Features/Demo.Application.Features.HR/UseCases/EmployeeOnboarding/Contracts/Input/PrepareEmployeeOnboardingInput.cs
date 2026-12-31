using DataArc.Orchestrator;

namespace Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Contracts.Input
{
    public sealed class PrepareEmployeeOnboardingInput : IOrchestratorInput
    {
        public string UserName { get; set; } = string.Empty;
    }
}