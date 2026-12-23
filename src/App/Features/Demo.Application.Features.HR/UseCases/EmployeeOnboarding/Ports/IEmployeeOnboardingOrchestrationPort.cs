using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Orchestration.Input;
using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Orchestration.Ouput;

namespace Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Ports
{
    public interface IEmployeeOnboardingOrchestrationPort
    {
        Task<EmployeeOnboardingPreparationOutput> PrepareEmployeeOnboardingAsync(EmployeeOnboardingPreparationInput input);
        Task<EmployeeOnboardingOutput> OnboardEmployeeAsync(EmployeeOnboardingInput input);
    }
}