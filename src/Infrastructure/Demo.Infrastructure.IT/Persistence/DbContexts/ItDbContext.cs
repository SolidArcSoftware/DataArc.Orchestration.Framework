using Demo.Infrastructure.IT.Persistence.DbModels;
using Microsoft.EntityFrameworkCore;

namespace Demo.Infrastructure.IT.Persistence.DbContexts
{
    public class ItDbContext : DbContext
    {
        public ItDbContext(DbContextOptions<ItDbContext> dbContextOptions) 
            : base(dbContextOptions) { }

        public DbSet<AccessRequest>? AccessRequest { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}