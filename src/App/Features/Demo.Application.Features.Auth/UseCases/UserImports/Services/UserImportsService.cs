using Demo.Application.Features.Auth.UseCases.UserImports.Contracts.Input;
using Demo.Application.Features.Auth.UseCases.UserImports.Dtos;
using Demo.Application.Features.Auth.UseCases.UserImports.Ports;

namespace Demo.Application.Features.Auth.UseCases.UserImports.Services
{
    internal sealed class UserImportsService : IUserImportsService
    {
        readonly IAuthOrchestrationPort _authOrchestration;
        public UserImportsService(IAuthOrchestrationPort authOrchestration)
        {
            _authOrchestration = authOrchestration;
        }

        public async Task<ImportUsersResponseDto> ImportUserData()
        {
            var result = await _authOrchestration.ImportUsersDataAsync(new ImportUsersInput() {
                ImportCountCount = 100_000,
                ImportBatchSize = 100_000,
            });

            return new ImportUsersResponseDto()
            {
                TotalRecordsProcessed = result.TotalRecordsProcessed,
                Errors = result.Errors ?? new List<string>()
            };
        }
    }
}