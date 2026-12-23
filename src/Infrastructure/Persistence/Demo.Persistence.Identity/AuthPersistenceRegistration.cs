using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using Demo.Application.Domain.Identity.Repositories;
using Demo.Persistence.Identity.DbContextst;
using Demo.Persistence.Identity.Repositories;

namespace Demo.Persistence.Identity
{
    public static class AuthPersistenceRegistration
    {
        public static IServiceCollection AddIdentityPersistence(
            this IServiceCollection services,
            ConfigurationManager configurationManager)
        {
            services.AddDbContextFactory<AuthDbContext>(
                options =>
                    options.UseSqlServer(
                        configurationManager.GetConnectionString(
                            "SASAuthDb")),
                ServiceLifetime.Scoped);

            // Repository
            services.TryAddScoped<IIDentityRepository, IDentityRepository>();

            return services;
        }
    }
}