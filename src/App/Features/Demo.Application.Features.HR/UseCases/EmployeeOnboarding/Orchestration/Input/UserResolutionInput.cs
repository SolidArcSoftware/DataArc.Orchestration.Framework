using DataArc.Orchestrator;

namespace Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Orchestration.Input
{
    public class UserResolutionInput : IOrchestratorInput
    {
        public string UserName { get; set; }
    }
}