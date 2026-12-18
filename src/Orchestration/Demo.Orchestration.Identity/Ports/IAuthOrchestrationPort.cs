using Demo.Orchestration.Identity.Orchestrators.Input;
using Demo.Orchestration.Identity.Orchestrators.Output;

namespace Demo.Orchestration.Identity.Ports
{
    public interface IAuthOrchestrationPort
    {
        Task<UserResolutionOutput> ResolveUserAsync(UserResolutionInput input);
        Task<ImportUsersOutput> ImportUsersDataAsync(ImportUsersInput input);
    }
}