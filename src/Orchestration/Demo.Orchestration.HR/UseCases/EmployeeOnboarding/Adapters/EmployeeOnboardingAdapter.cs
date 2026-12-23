using DataArc.Orchestrator;

using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Orchestration.Input;
using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Orchestration.Ouput;
using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Ports;
using Demo.Orchestration.HR.UseCases.EmployeeOnboarding.Orchestrators;

namespace Demo.Orchestration.HR.UseCases.EmployeeOnboarding.Adapters
{
    internal class EmployeeOnboardingAdapter : IEmployeeOnboardingOrchestrationPort
    {
        private readonly IOrchestrator _orchestrator;
        public EmployeeOnboardingAdapter(IOrchestrator orchestrator)
        {
            _orchestrator = orchestrator;
        }

        public async Task<EmployeeOnboardingPreparationOutput> PrepareEmployeeOnboardingAsync(EmployeeOnboardingPreparationInput input) 
            => await _orchestrator.OrchestrateAsync<EmployeeOnboardingPreparationOrchestrator, EmployeeOnboardingPreparationOutput>(input, new EmployeeOnboardingPreparationOutput());

        public async Task<EmployeeOnboardingOutput> OnboardEmployeeAsync(EmployeeOnboardingInput input) 
            => await _orchestrator.OrchestrateAsync<EmployeeOnboardingOrchestrator, EmployeeOnboardingOutput>(input, new EmployeeOnboardingOutput());
    }
}