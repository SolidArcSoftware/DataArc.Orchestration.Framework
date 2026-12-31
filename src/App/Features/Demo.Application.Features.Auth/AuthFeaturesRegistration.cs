using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using Demo.Application.Features.Auth.UseCases.UserImports.Services;

namespace Demo.Application.Features.Auth
{
    public static class AuthFeaturesRegistration
    {
        public static IServiceCollection AddAuthFeatures(this IServiceCollection services)
        {
            // Auth features / services
            services.TryAddScoped<IUserImportsService, UserImportsService>();

            return services;
        }
    }
}