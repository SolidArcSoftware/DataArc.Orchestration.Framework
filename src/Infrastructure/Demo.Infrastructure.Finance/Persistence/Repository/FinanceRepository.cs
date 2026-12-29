using Microsoft.EntityFrameworkCore;

using Demo.Infrastructure.Finance.Persistence.DbContexts;
using Demo.Application.Domain.Finance.Repositories;
using Demo.Application.Domain.Finance.Entities;

namespace Demo.Infrastructure.Finance.Persistence.Repository
{
    internal class FinanceRepository : IFinanceRepository
    {
        private readonly IDbContextFactory<FinanceDbContext> _financeDbContextFactory;

        public FinanceRepository(IDbContextFactory<FinanceDbContext> financeDbContextFactor) {
            _financeDbContextFactory = financeDbContextFactor;
        }

        public async Task<PayRollRecordDomainEntity> GetPayRollRecordByEmployeeIdAsync(int EmployeeId)
        {
            var payrollContext = await _financeDbContextFactory.CreateDbContextAsync();
            var payrollRecord = await payrollContext.PayrollRecord!.Where(pr => pr.EmployeeId == EmployeeId).FirstOrDefaultAsync();

            if (payrollRecord == null)
                return new();

            return new PayRollRecordDomainEntity()
            {
                AnnualSalay = payrollRecord.AnnualSalary,
                CurrencyCode = payrollRecord.CurrencyCode,
                IsActive = payrollRecord.IsActive,
                EmployeeId = payrollRecord.EmployeeId,
            };
        }
    }
}