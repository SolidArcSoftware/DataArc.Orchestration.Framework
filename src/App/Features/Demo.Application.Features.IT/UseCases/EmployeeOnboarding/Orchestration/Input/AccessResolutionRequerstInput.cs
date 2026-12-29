using DataArc.Orchestrator;

namespace Demo.Application.Features.IT.UseCases.EmployeeOnboarding.Orchestration.Input
{
    public class AccessResolutionRequerstInput : IOrchestratorInput
    {
        public int EmployeeId { get; set; }
    }
}
