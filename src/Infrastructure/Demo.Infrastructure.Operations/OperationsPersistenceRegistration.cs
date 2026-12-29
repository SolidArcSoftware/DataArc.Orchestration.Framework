using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Demo.Infrastructure.Operations.DbContexts;

namespace Demo.Persistence.Modules.Operations
{
    public static class OperationsPersistenceRegistration
    {
        public static IServiceCollection AddOperationsPersistence(
            this IServiceCollection services,
            ConfigurationManager configurationManager)
        {
            services.AddDbContextFactory<OperationsDbContext>(
                options =>
                    options.UseSqlServer(
                        configurationManager.GetConnectionString(
                            "SASOpsDb")),
                ServiceLifetime.Scoped);

            return services;
        }
    }
}