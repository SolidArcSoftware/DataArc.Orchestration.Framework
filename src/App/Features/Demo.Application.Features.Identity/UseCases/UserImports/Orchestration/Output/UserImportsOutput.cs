using DataArc.Orchestrator;

namespace Demo.Application.Features.Identity.UseCases.UserImports.Orchestration.Output
{
    public class UserImportsOutput : IOrchestratorOutput
    {
        public List<string>? Errors { get; set; }
        public int TotalRecordsProcessed { get; set; }
    }
}