using DataArc.Orchestrator;

using Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Orchestration.Input;
using Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Orchestration.Ouput;
using Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Ports;

using Demo.Orchestration.Identity.UseCases.EmployeeOnboarding.Orchestrators;

namespace Demo.Orchestration.Identity.UseCases.EmployeeOnboarding.Adapters
{
    internal class EmployeeOnboardingOrchestrationAdapter : IEmployeeOnboardingOrchestrationPort
    {
        private readonly IOrchestrator _orchestrator;
        public EmployeeOnboardingOrchestrationAdapter(IOrchestrator orchestrator)
        {
            _orchestrator = orchestrator;
        }

        public async Task<EmployeeOnboardingPreparationOutput> PrepareEmployeeOnboardingAsync(EmployeeOnboardingPreparationInput input) 
            => await _orchestrator.OrchestrateAsync<EmployeeOnboardingPreparationOrchestrator, EmployeeOnboardingPreparationOutput>(input, new EmployeeOnboardingPreparationOutput());

        public async Task<EmployeeOnboardingOutput> OnboardEmployeeAsync(EmployeeOnboardingInput input) 
            => await _orchestrator.OrchestrateAsync<EmployeeOnboardingOrchestrator, EmployeeOnboardingOutput>(input, new EmployeeOnboardingOutput());
    }
}