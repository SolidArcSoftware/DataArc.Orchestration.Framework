using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Contracts.Input;
using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Contracts.Ouput;

namespace Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Ports
{
    public interface IHROrchestrationPort
    {
        Task<PrepareEmployeeOnboardingOutput> PrepareEmployeeOnboardingAsync(PrepareEmployeeOnboardingInput input);
        Task<OnboardEmployeeOutput> OnboardEmployeeAsync(OnboardEmployeeInput input);
    }
}