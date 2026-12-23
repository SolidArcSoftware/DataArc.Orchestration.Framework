using DataArc.Orchestrator;

using Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Orchestration.Input;
using Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Orchestration.Ouput;

namespace Demo.Orchestration.Identity.UseCases.EmployeeOnboarding.Orchestrators
{
    public class EmployeeOnboardingOrchestrator : Orchestrator<EmployeeOnboardingInput, EmployeeOnboardingOutput>
    {
        public override Task<EmployeeOnboardingOutput> ExecuteAsync(EmployeeOnboardingInput input, EmployeeOnboardingOutput output)
        {
            throw new NotImplementedException();
        }
    }
}