using DataArc.Core;
using DataArc.EntityFrameworkCore;
using Demo.Infrastructure.Finance.Persistence.DbContexts;
using Demo.Infrastructure.Finance.Persistence.DbModels;
using Demo.Infrastructure.HR.Persistence.DbContexts;
using Demo.Infrastructure.HR.Persistence.DbModels;
using Demo.Infrastructure.Identity.Persistence.DbContexts;
using Demo.Infrastructure.Identity.Persistence.DbModels;
using Demo.Infrastructure.IT.Persistence.DbContexts;
using Demo.Infrastructure.IT.Persistence.DbModels;
using Demo.Infrastructure.Operations.Persistence.DbContexts;
using Demo.Infrastructure.Operations.Persistence.DbModels;
using Demo.Modules.Finance;
using Demo.Modules.HR;
using Demo.Modules.Identity;
using Demo.Modules.IT;
using Demo.Modules.Operations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace Demo.Integration.Tests.Database
{
    internal abstract class DemoIntegrationTestBase
    {
        protected ServiceProvider ServiceProvider = null!;

        private IDatabaseFactory _databaseFactory = null!;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            var configuration = new ConfigurationManager();

            configuration
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile(
                    "appsettings.json",
                    optional: false,
                    reloadOnChange: false);

            var licenseKey = configuration["DataArc:LicenseKey"];
            var services = new ServiceCollection();

            services
                .AddDataArcCore(options =>
                {
                    if (string.IsNullOrWhiteSpace(licenseKey))
                        options.UseServerKey();
                    else
                        options.UseKey(licenseKey);
                })
                .ConfigureDataArc();

            // The onboarding integration test intentionally composes the full demo.
            // HR owns the use case, but execution crosses Auth, HR, IT, Operations
            // and Finance persistence boundaries within the same physical database.
            //services.AddIdentityModule(configuration);
            services.AddIdentityModule(configuration);
            services.AddHRModule(configuration);
            services.AddITModule(configuration);
            services.AddOperationsModule(configuration);
            services.AddFinanceModule(configuration);

            ServiceProvider = services.BuildServiceProvider();
            _databaseFactory = ServiceProvider.GetRequiredService<IDatabaseFactory>();
        }

        [SetUp]
        public async Task SetupDatabase()
        {
            ResetDatabase();
            await SeedDatabaseAsync();
        }

        [OneTimeTearDown]
        public async Task OneTimeTearDown()
        {
            await ServiceProvider.DisposeAsync();
        }

        private void ResetDatabase()
        {
            var databaseBuilder =
                _databaseFactory.CreateDatabaseBuilder();

            var demoDatabase = databaseBuilder
                .IncludeDbContext<AuthDbContext>()
                .IncludeDbContext<HrDbContext>()
                .IncludeDbContext<ItDbContext>()
                .IncludeDbContext<OperationsDbContext>()
                .IncludeDbContext<FinanceDbContext>()
                .Build(
                    generateScripts: true,
                    applyChanges: true);

            demoDatabase.ExecuteDrop();
            demoDatabase.ExecuteCreate();
        }

        private async Task SeedDatabaseAsync()
        {
            var authDbContextFactory =
                ServiceProvider.GetRequiredService<IDbContextFactory<AuthDbContext>>();

            var hrDbContextFactory =
                ServiceProvider.GetRequiredService<IDbContextFactory<HrDbContext>>();

            var financeDbContextFactory =
                ServiceProvider.GetRequiredService<IDbContextFactory<FinanceDbContext>>();

            var itDbContextFactory =
                ServiceProvider.GetRequiredService<IDbContextFactory<ItDbContext>>();

            var operationsDbContextFactory =
                ServiceProvider.GetRequiredService<IDbContextFactory<OperationsDbContext>>();

            await using var authDbContext =
                await authDbContextFactory.CreateDbContextAsync();

            await using var hrDbContext =
                await hrDbContextFactory.CreateDbContextAsync();

            await using var financeDbContext =
                await financeDbContextFactory.CreateDbContextAsync();

            await using var itDbContext =
                await itDbContextFactory.CreateDbContextAsync();

            await using var operationsDbContext =
                await operationsDbContextFactory.CreateDbContextAsync();

            var now = DateTimeOffset.UtcNow;

            // Identity
            var user = new AuthUser
            {
                UserName = "integration.employee@solidarcsoftware.com",
                NormalizedUserName = "INTEGRATION.EMPLOYEE@SOLIDARCSOFTWARE.COM",
                Email = "integration.employee@solidarcsoftware.com",
                NormalizedEmail = "INTEGRATION.EMPLOYEE@SOLIDARCSOFTWARE.COM",
                EmailConfirmed = true
            };

            authDbContext.Set<AuthUser>().Add(user);

            await authDbContext.SaveChangesAsync();

            // HR - Employer and Department
            var employer = new Employer
            {
                Name = "SolidArcSoftware",
                Description = "Software Development Company"
            };

            var department = new Department
            {
                Name = "Information Technology",
                Description = "Information Technology Department"
            };

            hrDbContext.Set<Employer>().Add(employer);
            hrDbContext.Set<Department>().Add(department);

            await hrDbContext.SaveChangesAsync();

            // HR - Employee
            var employee = new Employee
            {
                UserId = user.Id,
                EmployerId = employer.Id,
                Salary = 95000.00m,
                IsArchived = false,
                CreatedUtc = now.UtcDateTime,
                LastUpdatedUtc = now,
                Notes = "Integration test employee onboarding",
                OnBoardingStatus = "Completed",
                Rating = 0
            };

            hrDbContext.Set<Employee>().Add(employee);

            await hrDbContext.SaveChangesAsync();

            // HR - Employee Department
            var employeeDepartment = new EmployeeDepartment
            {
                EmployeeId = employee.Id,
                DepartmentId = department.Id
            };

            hrDbContext.Set<EmployeeDepartment>().Add(employeeDepartment);

            await hrDbContext.SaveChangesAsync();

            // Finance - Payroll Record
            var payrollRecord = new PayrollRecord
            {
                EmployeeId = employee.Id,
                AnnualSalary = employee.Salary,
                CurrencyCode = "USD",
                IsActive = true,
                CreatedOnUtc = now
            };

            financeDbContext.Set<PayrollRecord>().Add(payrollRecord);

            await financeDbContext.SaveChangesAsync();

            // IT - Access Request
            var accessRequest = new AccessRequest
            {
                EmployeeId = employee.Id,
                EmailAddress = user.Email!,
                AccessLevel = "Standard",
                RequestStatus = "Requested",
                RequestedOnUtc = now,
                CompletedOnUtc = null
            };

            itDbContext.Set<AccessRequest>().Add(accessRequest);

            await itDbContext.SaveChangesAsync();

            // Operations - Onboarding Task
            var onboardingTask = new OnboardingTask
            {
                EmployeeId = employee.Id,
                TaskName = "Complete employee onboarding",
                TaskStatus = "Created",
                CreatedOnUtc = now,
                DueDateUtc = now.AddMonths(1),
                CompletedOnUtc = null
            };

            operationsDbContext.Set<OnboardingTask>().Add(onboardingTask);

            await operationsDbContext.SaveChangesAsync();
        }
    }
}