using Demo.Application.Domain.Operations.Entities;

namespace Demo.Application.Domain.Operations.Repositories
{
    public interface IOperationsRepository
    {
        Task<OnboardingTaskDomainEntity> GetOnbardingTaskByEmployeeIdAsync(int employeeId);
    }
}
