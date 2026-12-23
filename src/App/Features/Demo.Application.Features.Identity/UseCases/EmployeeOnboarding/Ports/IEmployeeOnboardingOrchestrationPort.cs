using Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Orchestration.Input;
using Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Orchestration.Ouput;

namespace Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Ports
{
    public interface IEmployeeOnboardingOrchestrationPort
    {
        Task<EmployeeOnboardingPreparationOutput> PrepareEmployeeOnboardingAsync(EmployeeOnboardingPreparationInput input);
        Task<EmployeeOnboardingOutput> OnboardEmployeeAsync(EmployeeOnboardingInput input);
    }
}