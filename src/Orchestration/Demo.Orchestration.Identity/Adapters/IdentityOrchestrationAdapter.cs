using DataArc.Orchestrator;
using Demo.Orchestration.Identity.Ports;
using Demo.Orchestration.Identity.UseCases.EmployeeOnboarding.Orchestrators.Input;
using Demo.Orchestration.Identity.UseCases.EmployeeOnboarding.Orchestrators.Output;
using Demo.Orchestration.Identity.UseCases.UserImports.Orchestrators;

namespace Demo.Orchestration.Identity.Adapters
{
    internal class IdentityOrchestrationAdapter : IAuthOrchestrationPort
    {
        private readonly IOrchestrator _orchestrator;

        public IdentityOrchestrationAdapter(IOrchestrator orchestrator)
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