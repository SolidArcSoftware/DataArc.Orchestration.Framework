using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Demo.Integration.Tests.Database;

using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Services;
using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Dtos;

using Demo.Persistence.Auth.DBContexts;
using Demo.Persistence.HR.DbContexts;
using Demo.Persistence.Finance.DbContexts;
using Demo.Persistence.IT.DbContexts;
using Demo.Persistence.Operations.DbContexts;

using Demo.Persistence.Shared.DbModels;
using Demo.Persistence.HR.DbModels;
using Demo.Persistence.Finance.DbModels;
using Demo.Persistence.IT.DbModels;
using Demo.Persistence.Operations.DbModels;

namespace Demo.Integration.Tests.Modules.HR
{
    [TestFixture]
    [NonParallelizable]
    internal sealed class HRModuleIntegrationTests : DemoIntegrationTestBase
    {
        [Test]
        public async Task OnboardEmployee_Should_Execute_Complete_Workflow()
        {
            // Arrange
            await using var scope = ServiceProvider.CreateAsyncScope();

            var services = scope.ServiceProvider;

            var employeeOnboardingService =
                services.GetRequiredService<IEmployeeOnboardingService>();

            var request = new OnboardEmployeeRequestDto
            {
                UserName = "integration.employee@solidarcsoftware.com",
                AnnualSalary = 95_000,
                CurrencyCode = "USD",
                Reason = "Integration test employee onboarding"
            };

            // Act
            var response = await employeeOnboardingService.OnboardEmployeeAsync(request);

            // Assert orchestration response
            Assert.Multiple(() =>
            {
                Assert.That(response.FailureReason, Is.Null, response.FailureReason);
                Assert.That(response.EmployeeId, Is.GreaterThan(0));
                Assert.That(response.PayrollRecordId, Is.GreaterThan(0));
            });

            // Create independent persistence contexts
            await using var authDbContext = await services
                    .GetRequiredService<IDbContextFactory<AuthDbContext>>()
                    .CreateDbContextAsync();

            await using var hrDbContext =
                await services
                    .GetRequiredService<IDbContextFactory<HrDbContext>>()
                    .CreateDbContextAsync();

            await using var financeDbContext =
                await services
                    .GetRequiredService<IDbContextFactory<FinanceDbContext>>()
                    .CreateDbContextAsync();

            await using var itDbContext =
                await services
                    .GetRequiredService<IDbContextFactory<ItDbContext>>()
                    .CreateDbContextAsync();

            await using var operationsDbContext =
                await services
                    .GetRequiredService<IDbContextFactory<OperationsDbContext>>()
                    .CreateDbContextAsync();

            // Resolve identity
            var user = await authDbContext.Set<AuthUser>()
                .AsNoTracking()
                .SingleAsync(user => user.UserName == request.UserName);

            // Resolve HR records
            var employee = await hrDbContext.Set<Employee>()
                .AsNoTracking()
                .SingleAsync(employee => employee.UserId == user.Id);

            var employer = await hrDbContext.Set<Employer>()
                .AsNoTracking()
                .SingleAsync(employer => employer.Name == "SolidArcSoftware");

            var department = await hrDbContext.Set<Department>()
                .AsNoTracking()
                .SingleAsync(department => department.Name == "Information Technology");

            var employeeDepartment = await hrDbContext.Set<EmployeeDepartment>()
                .AsNoTracking()
                .SingleAsync(record => record.EmployeeId == employee.Id);

            // Resolve Finance record
            var payrollRecord = await financeDbContext.Set<PayrollRecord>()
                .AsNoTracking()
                .SingleAsync(record => record.EmployeeId == employee.Id);

            // Resolve IT record
            var accessRequest = await itDbContext.Set<AccessRequest>()
                .AsNoTracking()
                .SingleAsync(record => record.EmployeeId == employee.Id);

            // Resolve Operations record
            var onboardingTask = await operationsDbContext.Set<OnboardingTask>()
                .AsNoTracking()
                .SingleAsync(record => record.EmployeeId == employee.Id);

            // Assert persisted workflow
            Assert.Multiple(() =>
            {
                // HR
                Assert.That(employee.Id, Is.EqualTo(response.EmployeeId));
                Assert.That(employee.UserId, Is.EqualTo(user.Id));
                Assert.That(employee.EmployerId, Is.EqualTo(employer.Id));
                Assert.That(employee.Salary, Is.EqualTo(request.AnnualSalary));
                Assert.That(employee.Notes, Is.EqualTo(request.Reason));
                Assert.That(employee.OnBoardingStatus, Is.EqualTo("Completed"));
                Assert.That(employee.IsArchived, Is.False);

                // Department assignment
                Assert.That(employeeDepartment.DepartmentId, Is.EqualTo(department.Id));

                // Finance
                Assert.That(payrollRecord.Id, Is.EqualTo(response.PayrollRecordId));
                Assert.That(payrollRecord.AnnualSalary, Is.EqualTo(request.AnnualSalary));
                Assert.That(payrollRecord.CurrencyCode, Is.EqualTo(request.CurrencyCode));
                Assert.That(payrollRecord.IsActive, Is.True);

                // IT
                Assert.That(accessRequest.EmailAddress, Is.EqualTo(user.Email));
                Assert.That(accessRequest.AccessLevel, Is.EqualTo("Standard"));
                Assert.That(accessRequest.RequestStatus, Is.EqualTo("Requested"));

                // Operations
                Assert.That(onboardingTask.TaskName, Is.EqualTo("Complete employee onboarding"));
                Assert.That(onboardingTask.TaskStatus, Is.EqualTo("Created"));
                Assert.That(onboardingTask.DueDateUtc, Is.Not.Null);
            });
        }
    }
}