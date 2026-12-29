using DataArc.Orchestrator;

namespace Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Orchestration.Input
{
    public class EmployeeResolutionInput : IOrchestratorInput
    {
        public int UserId { get; set; }

    }
}
