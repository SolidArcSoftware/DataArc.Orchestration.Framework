using DataArc.Orchestrator;

namespace Demo.Application.Features.Auth.UseCases.UserImports.Contracts.Output
{
    public class ImportUsersOutput : IOrchestratorOutput
    {
        public List<string>? Errors { get; set; }
        public int TotalRecordsProcessed { get; set; }
    }
}