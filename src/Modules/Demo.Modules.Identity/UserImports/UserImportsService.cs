using Demo.Application.Features.Identity.UseCases.UserImports.Dtos;
using Demo.Application.Features.Identity.UseCases.UserImports.Services;
using Demo.Orchestration.Identity.Orchestrators.Input;
using Demo.Orchestration.Identity.Ports;

namespace Demo.Modules.Identity.UserImports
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