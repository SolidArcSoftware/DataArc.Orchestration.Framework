using Microsoft.EntityFrameworkCore;

using Demo.Infrastructure.Finance.Persistence.DbContexts;
using Demo.Application.Domain.Finance.Repositories;

namespace Demo.Infrastructure.Finance.Persistence.Repository
{
    internal class FinanceRepository : IFinanceRepository
    {
        private readonly IDbContextFactory<FinanceDbContext> _financeDbContextFactory;

        public FinanceRepository(IDbContextFactory<FinanceDbContext> financeDbContextFactor) {
            _financeDbContextFactory = financeDbContextFactor;
        }

        public async Task Test() {
            var context = await _financeDbContextFactory.CreateDbContextAsync();
        }
    }
}