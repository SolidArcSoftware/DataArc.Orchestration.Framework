using Microsoft.EntityFrameworkCore;

using Demo.Application.Domain.Operations.Entities;
using Demo.Application.Domain.Operations.Repositories;
using Demo.Infrastructure.Operations.Persistence.DbContexts;

namespace Demo.Infrastructure.Operations.Persistence.Repositories
{
    internal class OperationsRepository : IOperationsRepository
    {
        private readonly IDbContextFactory<OperationsDbContext> _dbContextFactory;
        public OperationsRepository(IDbContextFactory<OperationsDbContext> dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }

        public async Task<OnboardingTaskDomainEntity> GetOnbardingTaskByEmployeeIdAsync(int employeeId)
        {
            var operationsDbContext = await _dbContextFactory.CreateDbContextAsync();

            var onboardingTask = await operationsDbContext.OnboardingTask
                !.Where(ob => ob.EmployeeId == employeeId)
                .FirstOrDefaultAsync();

            if (onboardingTask == null)
                return new();

            return new OnboardingTaskDomainEntity()
            {
                CreatedOnUtc = onboardingTask.CreatedOnUtc,
                CompletedOnUtc = onboardingTask.CompletedOnUtc,
                DueDateUtc = onboardingTask.DueDateUtc,
                TaskName = onboardingTask.TaskName,
                TaskStatus = onboardingTask.TaskStatus,
                EmployeeId = employeeId,
            };
        }
    }
}