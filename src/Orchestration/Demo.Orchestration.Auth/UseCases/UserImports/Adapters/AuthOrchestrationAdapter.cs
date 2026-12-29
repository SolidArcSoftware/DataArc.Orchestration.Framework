using DataArc.Orchestrator;

using Demo.Application.Features.Auth.UseCases.UserImports.Ports;

using Demo.Application.Features.Auth.UseCases.UserImports.Contracts.Input;
using Demo.Application.Features.Auth.UseCases.UserImports.Contracts.Output;

using Demo.Orchestration.Auth.UseCases.UserImports.Orchestrators;

namespace Demo.Orchestration.Auth.UseCases.UserImports.Adapters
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