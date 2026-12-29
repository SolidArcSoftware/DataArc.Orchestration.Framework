using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Demo.Application.Domain.Identity.Repositories;
using Demo.Infrastructure.Identity.Persistence.DbContexts;
using Demo.Infrastructure.Identity.Persistence.Repositories;

namespace Demo.Infrastructure.Identity
{
    public static class IdentityInfrastructureRegistration
    {
        public static IServiceCollection AddIdentityInfrastructure(
            this IServiceCollection services,
            ConfigurationManager configurationManager)
        {
            services.AddDbContextFactory<AuthDbContext>(options => options.UseSqlServer(configurationManager.GetConnectionString("SASAuthDb")));

            // Repository
            services.AddSingleton<IIDentityRepository, IDentityRepository>();

            return services;
        }
    }
}