using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Demo.Persistence.Finance.DbContexts;

namespace Demo.Persistence.Finance
{
    public static class FinancePersistenceRegistration
    {
        public static IServiceCollection AddFinancePersistence(
            this IServiceCollection services,
            ConfigurationManager configurationManager)
        {
            services.AddDbContextFactory<FinanceDbContext>(
                options =>
                    options.UseSqlServer(
                        configurationManager.GetConnectionString(
                            "SASFinanceDb")),
                ServiceLifetime.Scoped);

            return services;
        }
    }
}