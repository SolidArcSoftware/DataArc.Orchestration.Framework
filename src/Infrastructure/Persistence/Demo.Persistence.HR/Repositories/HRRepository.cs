using Microsoft.EntityFrameworkCore;

using Demo.Application.Domain.HR.Entities;
using Demo.Application.Domain.HR.Repositories;
using Demo.Persistence.HR.DbContexts;

namespace Demo.Persistence.HR.Repositories
{
    internal class HRRepository : IHRRepository
    {
        private readonly IDbContextFactory<HrDbContext> _hrDbContextFactory;

        public HRRepository(IDbContextFactory<HrDbContext> hrDbContextFactory)
        {
            _hrDbContextFactory = hrDbContextFactory;
        }

        public async Task<EmployeeDomainModel> GetEmployeeByUserId(int userId)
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
                      employee.IsArchived
                  })
                  .FirstOrDefaultAsync();

                if (employee == null)
                    return new();

                return new EmployeeDomainModel()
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