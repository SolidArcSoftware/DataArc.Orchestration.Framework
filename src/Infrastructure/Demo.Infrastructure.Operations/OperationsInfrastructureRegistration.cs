using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using Demo.Application.Domain.Operations.Repositories;
using Demo.Infrastructure.Operations.Persistence.DbContexts;
using Demo.Infrastructure.Operations.Persistence.Repositories;

namespace Demo.Infrastructure.Operations
{
    public static class OperationsInfrastructureRegistration
    {
        public static IServiceCollection AddOperationsInfrastructure(this IServiceCollection services, ConfigurationManager configurationManager)
        {
            services.AddDbContextFactory<OperationsDbContext>(options => options.UseSqlServer(configurationManager.GetConnectionString("SASOpsDb")));

            // HR Logging
            services.AddLogging();

            // HR Repositories
            services.TryAddScoped<IOperationsRepository, OperationsRepository>();

            return services;
        }
    }
}