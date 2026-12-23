using Demo.Application.Domain.Identity.Repositories;
using Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Dtos;
using Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Ports;

namespace Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Services
{
    internal sealed class UserResolutionService : IUserResolutionService
    {
        private readonly IIDentityRepository _identityRepository;
        private readonly IAuthOrchestrationPort _authOrchestrationPort;

        public UserResolutionService(
            IIDentityRepository identityRepository,
            IAuthOrchestrationPort authOrchestrationPort)
        {
            _identityRepository = identityRepository;
            _authOrchestrationPort = authOrchestrationPort;
        }

        public async Task<UserResolutionResponseDto> ResolveUserAsync(
            string userName,
            CancellationToken cancellationToken = default)
        {
            var user = await _identityRepository
                .GetUserByNormalizedEmail(userName);

            var response = user is null
                ? new UserResolutionResponseDto()
                : new UserResolutionResponseDto
                {
                    UserId = user.UserId,
                    EmailAddress = user.EmailAddress!,
                    UserName = user.UserName!
                };

            // Policy execution - Business Rules

            // Observer outcomes dispatch

            // Orchestration
            //await _authOrchestrationPort.ResolveUserAsync(
            //    new UserResolutionInput
            //    {
            //        UserName = response.UserName
            //    });

            return response;
        }
    }
}