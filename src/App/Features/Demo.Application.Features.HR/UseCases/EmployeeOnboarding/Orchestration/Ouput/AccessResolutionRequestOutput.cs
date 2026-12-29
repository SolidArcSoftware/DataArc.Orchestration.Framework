using DataArc.Orchestrator;

namespace Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Orchestration.Ouput
{
    public class AccessResolutionRequestOutput : IOrchestratorOutput
    {
        public int EmployeeId { get; set; }
        public string AccessLevel { get; set; } = string.Empty;
        public DateTimeOffset? CompletedOnUTC { get; set; }
        public DateTimeOffset? RequestedOnUTC { get; set; }
        public string EmailAddress { get; set; } = string.Empty;
        public string RequestStatus { get; set; } = string.Empty;
    }
}