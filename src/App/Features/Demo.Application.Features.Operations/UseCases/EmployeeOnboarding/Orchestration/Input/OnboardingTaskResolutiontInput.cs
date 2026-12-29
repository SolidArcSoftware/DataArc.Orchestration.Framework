using DataArc.Orchestrator;

namespace Demo.Application.Features.Operations.UseCases.EmployeeOnboarding.Orchestration.Input
{
    public class OnboardingTaskResolutiontInput : IOrchestratorInput
    {
        public int EmployeeId { get; set; }
    }
}
