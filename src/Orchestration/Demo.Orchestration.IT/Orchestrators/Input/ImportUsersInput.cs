using DataArc.Orchestrator;

namespace Demo.Orchestration.IT.Orchestrators.Input
{
    public class ImportUsersInput : IOrchestratorInput
    {
        public int ImportCountCount { get; set; }
        public int ImportBatchSize { get; set; }
    }
}