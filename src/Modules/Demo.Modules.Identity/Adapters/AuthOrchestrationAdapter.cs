using DataArc.Orchestrator;

using Demo.Orchestration.Identity.Orchestrators;
using Demo.Orchestration.Identity.Orchestrators.Input;
using Demo.Orchestration.Identity.Orchestrators.Output;
using Demo.Orchestration.Identity.Ports;

namespace Demo.Modules.Identity.Adapters
{
    internal class AuthOrchestrationAdapter : IAuthOrchestrationPort
    {
        private readonly IOrchestrator _orchestrator;

        public AuthOrchestrationAdapter(IOrchestrator orchestrator)
        {
            _orchestrator = orchestrator;
        }

        public async Task<ImportUsersOutput> ImportUsersDataAsync(
            ImportUsersInput input)
            => await _orchestrator
                .OrchestrateAsync<ImportUsersDataOrchestrator, ImportUsersOutput>(
                    input,
                    new ImportUsersOutput());

        public async Task<UserResolutionOutput> ResolveUserAsync(
            UserResolutionInput input)
            => await _orchestrator
                .OrchestrateAsync<UserResolutionOrchestrator, UserResolutionOutput>(
                    input,
                    new UserResolutionOutput());
    }
}