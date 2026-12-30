using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using Demo.Persistence.HR.DbContexts;
using Demo.Persistence.HR.SeedWork;

using Demo.Persistence.Shared.SeedWork;

namespace Demo.Persistence.Modules.HR
{
    public static class HRPersistenceRegistration
    {
        public static IServiceCollection AddHrPersistence(
            this IServiceCollection services,
            ConfigurationManager configurationManager)
        {
            services.AddDbContextFactory<HrDbContext>(
                options =>
                    options.UseSqlServer(
                        configurationManager.GetConnectionString(
                            "DataArcDemoDb")),
                ServiceLifetime.Scoped);

            services.TryAddKeyedScoped<IDatabaseSeeder, HRDatabaseSeeder>("HRDatabaseSeeder");

            return services;
        }
    }
}