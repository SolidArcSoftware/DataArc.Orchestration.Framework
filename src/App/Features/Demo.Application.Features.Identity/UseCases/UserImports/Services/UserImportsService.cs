using Demo.Application.Features.Identity.UseCases.UserImports.Dtos;
using Demo.Application.Features.Identity.UseCases.UserImports.Orchestration.Input;
using Demo.Application.Features.Identity.UseCases.UserImports.Orchestration.Output;
using Demo.Application.Features.Identity.UseCases.UserImports.Ports;

namespace Demo.Application.Features.Identity.UseCases.UserImports.Services
{
    internal sealed class UserImportsService : IUserImportsService
    {
        readonly IUserImportsOrchestrationPort _userImportsOrchestrationPort;
        public UserImportsService(IUserImportsOrchestrationPort userImportsOrchestrationPort)
        {
            _userImportsOrchestrationPort = userImportsOrchestrationPort;
        }

        public async Task<UsersImportsResponseDto> ImportUserData()
        {
            UserImportsOutput output = await _userImportsOrchestrationPort.ImportUsersDataAsync(new UserImportsInput() 
            {
                ImportCountCount = 100_000,
                ImportBatchSize = 100_000,
            });

            return new UsersImportsResponseDto()
            {
                TotalRecordsProcessed = output.TotalRecordsProcessed,
                Errors = output.Errors ?? new List<string>()
            };
        }
    }
}