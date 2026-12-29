using Demo.Application.Domain.IT.Entities;

namespace Demo.Application.Domain.IT.Repositories
{
    public interface IITRepository
    {
        Task<AccessRequestsDomainEntity> GetEmployeeAccessRequestByEmployeeIdAsync(int employeeId);
    }
}
