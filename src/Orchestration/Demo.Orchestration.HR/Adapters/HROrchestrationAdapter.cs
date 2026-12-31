using DataArc.Orchestrator;
using Demo.Orchestration.HR.Orchestrators;

using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Contracts.Input;
using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Contracts.Ouput;
using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Ports;

namespace Demo.Orchestration.HR.Adapters
{
    internal class HROrchestrationAdapter : IHROrchestrationPort
    {
        private readonly IOrchestrator _orchestrator;
        public HROrchestrationAdapter(IOrchestrator orchestrator)
        {
            _orchestrator = orchestrator;
        }

        public async Task<PrepareEmployeeOnboardingOutput> PrepareEmployeeOnboardingAsync(PrepareEmployeeOnboardingInput input) 
            => await _orchestrator.OrchestrateAsync<
                PrepareEmployeeOnboardingOrchestrator, 
                    PrepareEmployeeOnboardingOutput>(input, new PrepareEmployeeOnboardingOutput());

        public async Task<OnboardEmployeeOutput> OnboardEmployeeAsync(OnboardEmployeeInput input) 
            => await _orchestrator.OrchestrateAsync<
                    OnboardEmployeeOrchestrator, OnboardEmployeeOutput>(input, new OnboardEmployeeOutput());
    }
}