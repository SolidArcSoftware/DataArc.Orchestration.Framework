using DataArc.Orchestrator;

namespace Demo.Application.Features.Operations.UseCases.EmployeeOnboarding.Orchestration.Output
{
    public class OnboardingTaskResolutionOutput : IOrchestratorOutput
    {
        public int EmployeeId { get; set; }
        public DateTimeOffset? CreatedOnUtc { get; set; }
        public DateTimeOffset? CompletedOnUtc { get; set; }
        public DateTimeOffset? DueDateUtc { get; set; }
        public string TaskStatus { get; set; } = string.Empty;
        public string TaskName { get; set; } = string.Empty;
    }
}