using DataArc.Orchestrator;

namespace Demo.Application.Features.Identity.UseCases.UserImports.Orchestration.Input
{
    public class UserImportsInput : IOrchestratorInput
    {
        public int ImportCountCount { get; set; }
        public int ImportBatchSize { get; set; }
    }
}