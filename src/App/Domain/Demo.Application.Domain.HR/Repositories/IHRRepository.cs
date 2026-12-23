using Demo.Application.Domain.HR.Entities;

namespace Demo.Application.Domain.HR.Repositories
{
    public interface IHRRepository
    {
        Task<EmployeeDomainEntity> GetEmployeeByUserId(int userId);
    }
}