using Microsoft.EntityFrameworkCore;
using Demo.Persistence.Operations.DbModels;

namespace Demo.Persistence.Operations.DbContexts
{
    public class OperationsDbContext : DbContext
    {
        public OperationsDbContext(DbContextOptions<OperationsDbContext> dbContextOptions) 
            : base(dbContextOptions) { }

        public DbSet<OnboardingTask>? OnboardingTask { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}