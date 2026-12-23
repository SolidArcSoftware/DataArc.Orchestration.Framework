using DataArc.Orchestrator;

namespace Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Orchestration.Ouput
{
    public sealed class EmployeeOnboardingOutput : IOrchestratorOutput
    {
        public int EmployeeId { get; set; }
        public int PayrollRecordId { get; set; }
    }
}