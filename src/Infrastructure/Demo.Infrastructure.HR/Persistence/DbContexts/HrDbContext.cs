using Demo.Infrastructure.HR.Persistence.DbModels;
using Microsoft.EntityFrameworkCore;

namespace Demo.Infrastructure.HR.Persistence.DbContexts
{
    public class HrDbContext(DbContextOptions<HrDbContext> dbContextOptions) : DbContext(dbContextOptions)
    {
        public DbSet<Employer>? Employer { get; set; }
        public DbSet<Employee>? Employee { get; set; }
        public DbSet<Department>? Department { get; set; }
        public DbSet<EmployeeDepartment> EmployeeDepartment { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employer>()
                .Property(x => x.Description)
                .HasColumnType("text");

            modelBuilder.Entity<EmployeeDepartment>()
                .HasIndex(x => new
                {
                    x.EmployeeId,
                    x.DepartmentId
                })
                .IsUnique();
        }
    }
}