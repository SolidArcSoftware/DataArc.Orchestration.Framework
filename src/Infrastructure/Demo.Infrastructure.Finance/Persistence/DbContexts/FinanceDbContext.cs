using Demo.Infrastructure.Finance.Persistence.DbModels;
using Microsoft.EntityFrameworkCore;

namespace Demo.Infrastructure.Finance.Persistence.DbContexts
{
    public class FinanceDbContext : DbContext
    {
        public FinanceDbContext(DbContextOptions<FinanceDbContext> dbContextOptions)
            : base(dbContextOptions) { }

        public DbSet<PayrollRecord>? PayrollRecord { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}