using DataArc.Orchestrator;

namespace Demo.Orchestration.Identity.Orchestrators.Output
{
    public class ImportUsersOutput : IOrchestratorOutput
    {
        public List<string>? Errors { get; set; }
        public int TotalRecordsProcessed { get; set; }
    }
}