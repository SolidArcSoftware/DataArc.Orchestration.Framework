using Demo.Application.Features.Identity.UserResolution.Dtos;

namespace Demo.Application.Features.Identity.UserResolution.Services
{
    public interface IUserResolutionService
    {
        Task<UserResolutionResponseDto> ResolveUserAsync(string UserName, CancellationToken cancellationToken = default);
    }
}