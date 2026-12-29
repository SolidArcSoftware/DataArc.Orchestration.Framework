using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using Demo.Infrastructure.Finance.Persistence.DbContexts;
using Demo.Application.Domain.Finance.Repositories;
using Demo.Infrastructure.Finance.Persistence.Repository;

namespace Demo.Infrastructure.Finance
{
    public static class FinanceInfrastructureRegistration
    {
        public static IServiceCollection AddFinanceInfrastructure(
            this IServiceCollection services,
            ConfigurationManager configurationManager)
        {
            services.AddDbContextFactory<FinanceDbContext>(options => options.UseSqlServer(configurationManager.GetConnectionString("SASFinanceDb")));

            // HR Logging
            services.AddLogging();

            // HR Repositories
            services.TryAddScoped<IFinanceRepository, FinanceRepository>();

            return services;
        }
    }
}