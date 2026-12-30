using Demo.Persistence.Finance.DbModels;
using Microsoft.EntityFrameworkCore;

namespace Demo.Persistence.Finance.DbContexts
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