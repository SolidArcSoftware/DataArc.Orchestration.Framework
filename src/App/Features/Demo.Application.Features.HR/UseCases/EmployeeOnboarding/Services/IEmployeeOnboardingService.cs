using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Dtos;

namespace Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Services
{
    public interface IEmployeeOnboardingService
    {
        Task<EmployeeOnboardingResponseDto> OnboardEmployeeAsync(EmployeeOnboardingRequestDto onboardEmployeeRequest);
    }
}