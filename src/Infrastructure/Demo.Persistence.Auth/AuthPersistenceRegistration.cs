using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Demo.Persistence.Auth.DBContexts;

namespace Demo.Persistence.Auth
{
    public static class AuthPersistenceRegistration
    {
        public static IServiceCollection AddAuthPersistence(
            this IServiceCollection services,
            ConfigurationManager configurationManager)
        {
            return services.AddDbContextFactory<AuthDbContext>(
                options =>
                    options.UseSqlServer(
                        configurationManager.GetConnectionString(
                            "DataArcDemoDb")),
                ServiceLifetime.Scoped);
        }
    }
}