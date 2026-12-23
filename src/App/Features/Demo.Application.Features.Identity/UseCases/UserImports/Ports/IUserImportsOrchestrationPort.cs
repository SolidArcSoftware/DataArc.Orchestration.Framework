using Demo.Application.Features.Identity.UseCases.UserImports.Orchestration.Input;
using Demo.Application.Features.Identity.UseCases.UserImports.Orchestration.Output;

namespace Demo.Application.Features.Identity.UseCases.UserImports.Ports
{
    public interface IUserImportsOrchestrationPort
    {
        Task<UserImportsOutput> ImportUsersDataAsync(UserImportsInput input);
    }
}