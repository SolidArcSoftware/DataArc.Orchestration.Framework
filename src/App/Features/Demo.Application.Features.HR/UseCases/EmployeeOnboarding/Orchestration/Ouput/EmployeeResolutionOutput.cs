using DataArc.Orchestrator;

namespace Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Orchestration.Ouput
{
    public class EmployeeResolutionOutput : IOrchestratorOutput
    {
        public int EmployeeId { get; set; }
        public string OnBoardingStatus { get; set; } = string.Empty;
        public bool IsArchived { get; set; }
    }
}
