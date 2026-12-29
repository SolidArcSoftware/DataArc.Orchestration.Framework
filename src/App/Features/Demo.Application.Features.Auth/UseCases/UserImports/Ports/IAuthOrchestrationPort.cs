using Demo.Application.Features.Auth.UseCases.UserImports.Contracts.Input;
using Demo.Application.Features.Auth.UseCases.UserImports.Contracts.Output;

namespace Demo.Application.Features.Auth.UseCases.UserImports.Ports
{
    public interface IAuthOrchestrationPort
    {
        Task<ImportUsersOutput> ImportUsersDataAsync(ImportUsersInput input);
    }
}
