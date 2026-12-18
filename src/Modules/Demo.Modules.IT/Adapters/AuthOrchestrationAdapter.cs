using DataArc.Orchestrator;
using Demo.Orchestration.IT.Orchestrators;
using Demo.Orchestration.IT.Orchestrators.Input;
using Demo.Orchestration.IT.Orchestrators.Output;
using Demo.Orchestration.IT.Ports;

namespace Demo.Modules.IT.Adapters
{
    internal class AuthOrchestrationAdapter : IAuthOrchestrationPort
    {
        private readonly IOrchestrator _orchestrator;

        public AuthOrchestrationAdapter(IOrchestrator orchestrator)
        {
            _orchestrator = orchestrator;
        }

        public async Task<ImportUsersOutput> ImportUsersDataAsync(ImportUsersInput input)
            => await _orchestrator
                .OrchestrateAsync<ImportUsersDataOrchestrator, ImportUsersOutput>(
                    input,
                    new ImportUsersOutput());
    }
}