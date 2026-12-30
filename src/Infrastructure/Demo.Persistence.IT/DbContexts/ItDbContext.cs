using Microsoft.EntityFrameworkCore;
using Demo.Persistence.IT.DbModels;

namespace Demo.Persistence.IT.DbContexts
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