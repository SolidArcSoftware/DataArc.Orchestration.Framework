using DataArc.Orchestrator;

namespace Demo.Orchestration.Identity.Orchestrators.Output
{
    public class UserResolutionOutput : IOrchestratorOutput
    {
        public int UserId { get; set; }
    }
}