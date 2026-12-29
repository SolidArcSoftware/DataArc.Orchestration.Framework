using Demo.Application.Domain.Finance.Entities;

namespace Demo.Application.Domain.Finance.Repositories
{
    public interface IFinanceRepository
    {
        Task<PayRollRecordDomainEntity> GetPayRollRecordByEmployeeIdAsync(int EmployeeId);
    }
}
