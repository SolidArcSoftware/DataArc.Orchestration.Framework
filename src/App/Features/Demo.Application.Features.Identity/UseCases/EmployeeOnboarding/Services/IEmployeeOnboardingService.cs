using Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Dtos;

namespace Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Services
{
    public interface IEmployeeOnboardingService
    {
        Task<EmployeeOnboardingResponseDto> OnboardEmployeeAsync(EmployeeOnboardingRequestDto onboardEmployeeRequest);
    }
}