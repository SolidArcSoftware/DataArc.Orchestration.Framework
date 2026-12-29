using Microsoft.EntityFrameworkCore;
using Demo.Infrastructure.HR.Persistence.DbContexts;
using Demo.Application.Domain.HR.Entities;
using Demo.Application.Domain.HR.Repositories;

namespace Demo.Infrastructure.HR.Persistence.Repositories
{
    internal class HrRepository : IHRRepository
    {
        private readonly IDbContextFactory<HrDbContext> _hrDbContextFactory;

        public HrRepository(IDbContextFactory<HrDbContext> hrDbContextFactory)
        {
            _hrDbContextFactory = hrDbContextFactory;
        }

        public async Task<EmployeeDomainEntity> GetEmployeeByUserId(int userId)
        {
            var hrDbContext = await _hrDbContextFactory.CreateDbContextAsync();

            try
            {
                var employee = await hrDbContext.Employee!
                  .AsNoTracking()
                  .Where(employee =>
                      employee.UserId == userId)
                  .Select(employee => new
                  {
                      employee.Id,
                      employee.OnBoardingStatus,
                      employee.IsArchived,
                  })
                  .FirstOrDefaultAsync();

                if (employee == null)
                    return new();

                return new EmployeeDomainEntity()
                {
                    EmployeeId = employee.Id,
                    IsArchived = employee.IsArchived,
                    OnBoardingStatus = employee.OnBoardingStatus!,
                };
            }
            finally
            {
                hrDbContext?.Dispose();
            }
        }
    }
}