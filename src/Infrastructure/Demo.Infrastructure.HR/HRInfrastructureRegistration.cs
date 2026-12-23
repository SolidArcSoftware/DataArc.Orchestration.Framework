using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using Demo.Application.Domain.HR.Repositories;

using Demo.Infrastructure.HR.Persistence.DbContexts;
using Demo.Infrastructure.HR.Persistence.Repositories;
using Demo.Infrastructure.HR.Messaging;

namespace Demo.Infrastructure.HR
{
    public static class HRInfrastructureRegistration
    {
        public static IServiceCollection AddHRInfrastructure(
            this IServiceCollection services,
            ConfigurationManager configurationManager)
        {
            services.AddDbContextFactory<HrDbContext>(
                options =>
                    options.UseSqlServer(
                        configurationManager.GetConnectionString(
                            "SASHRDb")),
                ServiceLifetime.Scoped);

            // HR Logging
            services.AddLogging();

            // HR Messaging
            services.AddSingleton<HROrchestrationRequestReply>();

            // HR Repositories
            // TODO: We might not need repos at all...
            services.TryAddScoped<IHRRepository, HrRepository>();

            return services;
        }
    }
}