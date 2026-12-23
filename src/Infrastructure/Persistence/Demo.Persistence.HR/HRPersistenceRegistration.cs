using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Demo.Persistence.HR.DbContexts;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Demo.Persistence.HR.Repositories;
using Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.Repositories;

namespace Demo.Persistence.HR
{
    public static class HRPersistenceRegistration
    {
        public static IServiceCollection AddHRPersistence(
            this IServiceCollection services,
            ConfigurationManager configurationManager)
        {
            services.AddDbContextFactory<HrDbContext>(
                options =>
                    options.UseSqlServer(
                        configurationManager.GetConnectionString(
                            "SASHRDb")),
                ServiceLifetime.Scoped);

            // Repository
            services.TryAddScoped<IEmployeeOnboardingRepository, EmployeeOnBoardingRepository>();

            return services;
        }
    }}
