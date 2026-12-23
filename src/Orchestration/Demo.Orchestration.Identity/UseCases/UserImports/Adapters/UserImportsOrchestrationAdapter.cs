using DataArc.Orchestrator;

using Demo.Application.Features.Identity.UseCases.UserImports.Orchestration.Input;
using Demo.Application.Features.Identity.UseCases.UserImports.Orchestration.Output;
using Demo.Application.Features.Identity.UseCases.UserImports.Ports;
using Demo.Orchestration.Identity.UseCases.UserImports.Orchestrators;

namespace Demo.Orchestration.Identity.UseCases.UserImports.Adapters
{
    internal class UserImportsOrchestrationAdapter : IUserImportsOrchestrationPort
    {
        private readonly IOrchestrator _orchestrator;

        public UserImportsOrchestrationAdapter(IOrchestrator orchestrator)
        {
            _orchestrator = orchestrator;
        }

        public async Task<UserImportsOutput> ImportUsersDataAsync(
            UserImportsInput input)
            => await _orchestrator
                .OrchestrateAsync<ImportUsersDataOrchestrator, UserImportsOutput>(
                    input,
                    new UserImportsOutput());

        //public async Task<UserResolutionOutput> ResolveUserAsync(
        //    UserResolutionInput input)
        //    => await _orchestrator
        //        .OrchestrateAsync<UserResolutionOrchestrator, UserResolutionOutput>(
        //            input,
        //            new UserResolutionOutput());
    }
}