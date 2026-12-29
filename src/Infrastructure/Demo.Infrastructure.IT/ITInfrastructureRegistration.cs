using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using Demo.Application.Domain.IT.Repositories;
using Demo.Infrastructure.IT.Persistence.DbContexts;
using Demo.Infrastructure.IT.Persistence.Repositories;

namespace Demo.Infrastructure.IT
{
    public static class ITInfrastructureRegistration
    {
        public static IServiceCollection AddITInfrastructure(
           this IServiceCollection services,
           ConfigurationManager configurationManager)
        {
            services.AddDbContextFactory<ItDbContext>(options => options.UseSqlServer(configurationManager.GetConnectionString("SASITDb")));

            // HR Logging
            services.AddLogging();

            // HR Repositories
            services.TryAddScoped<IITRepository, ITRepository>();

            return services;
        }
    }
}
