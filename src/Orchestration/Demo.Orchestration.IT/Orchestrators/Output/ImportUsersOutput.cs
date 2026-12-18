using DataArc.Orchestrator;

namespace Demo.Orchestration.IT.Orchestrators.Output
{
    public class ImportUsersOutput : IOrchestratorOutput
    {
        public List<string>? Errors { get; set; }
        public int TotalRecordsProcessed { get; set; }
    }
}