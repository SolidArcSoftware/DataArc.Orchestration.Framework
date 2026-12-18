using Demo.Orchestration.IT.Orchestrators.Input;
using Demo.Orchestration.IT.Orchestrators.Output;

namespace Demo.Orchestration.IT.Ports
{
    public interface IAuthOrchestrationPort
    {
        Task<ImportUsersOutput> ImportUsersDataAsync(ImportUsersInput input);
    }
}
