using DataArc.Orchestrator;

namespace Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Orchestration.Ouput
{
    public sealed class UserResolutionOutput : IOrchestratorOutput
    {
        public bool UserExists { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string? EmailAddress { get; set; }
    }
}
