using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.EntityFrameworkCore;

using Demo.Infrastructure.Identity.DbContextst;
using Demo.Infrastructure.Identity.Repositories;
using Demo.Application.Domain.Identity.Repositories;

namespace Demo.Infrastructure.Identity
{
    public static class IdentityInfrastructureRegistration
    {
        public static IServiceCollection AddIdentityInfrastructure(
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