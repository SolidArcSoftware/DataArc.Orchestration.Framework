using Demo.Application.Domain.HR.Entities;

namespace Demo.Application.Domain.HR.Repositories
{
    public interface IHRRepository
    {
        Task<EmployeeDomainModel> GetEmployeeByUserId(int userId);
    }
}