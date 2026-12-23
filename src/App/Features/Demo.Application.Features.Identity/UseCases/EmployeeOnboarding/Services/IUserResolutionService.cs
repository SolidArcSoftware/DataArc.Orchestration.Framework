using Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Dtos;

namespace Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Services
{
    public interface IUserResolutionService
    {
        Task<UserResolutionResponseDto> ResolveUserAsync(string UserName, CancellationToken cancellationToken = default);
    }
}