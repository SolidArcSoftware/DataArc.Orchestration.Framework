using DataArc.Orchestrator;

namespace Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Orchestration.Input
{
    public class UserResolutionInput : IOrchestratorInput
    {
        public string UserName { get; set; } = string.Empty;
    }
}