using DataArc.Orchestrator;

namespace Demo.Application.Features.Auth.UseCases.UserImports.Contracts.Input
{
    public class ImportUsersInput : IOrchestratorInput
    {
        public int ImportCountCount { get; set; }
        public int ImportBatchSize { get; set; }
    }
}