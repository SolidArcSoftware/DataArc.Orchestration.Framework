using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Demo.Modules.IT
{
    public static class AuthModuleRegistration
    {
        public static IServiceCollection AddIdentityModule(this IServiceCollection services, ConfigurationManager configurationManager)
        {
            

            return services;
        }
    }
}