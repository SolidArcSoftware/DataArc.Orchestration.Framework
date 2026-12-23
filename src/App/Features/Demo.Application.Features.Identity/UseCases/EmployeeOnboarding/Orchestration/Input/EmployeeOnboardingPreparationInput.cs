using DataArc.Orchestrator;

namespace Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Orchestration.Input
{
    public sealed class EmployeeOnboardingPreparationInput : IOrchestratorInput
    {
        public string UserName { get; set; } = string.Empty;
    }
}