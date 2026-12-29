using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Demo.Infrastructure.IT.DbContexts;

namespace Demo.Persistence.IT
{
    public static class ITPersistenceRegistration
    {
        public static IServiceCollection AddITPersistence(
            this IServiceCollection services,
            ConfigurationManager configurationManager)
        {
            services.AddDbContextFactory<ItDbContext>(
                options =>
                    options.UseSqlServer(
                        configurationManager.GetConnectionString(
                            "SASITDb")),
                ServiceLifetime.Scoped);

            return services;
        }
    }
}