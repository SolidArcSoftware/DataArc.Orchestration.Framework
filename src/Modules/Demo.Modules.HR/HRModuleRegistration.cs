using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using Demo.Application.Domain.HR.Policies;
using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Services;
using Demo.Modules.HR.Adapters;
using Demo.Modules.HR.Services;
using Demo.Orchestration.HR;
using Demo.Orchestration.HR.Ports;
using Demo.Persistence.HR;

namespace Demo.Modules.HR
{
    public static class HRModuleRegistration
    {
        public static IServiceCollection AddHRModule(this IServiceCollection services, ConfigurationManager configurationManager)
        {
            //HR Logging
            services.AddLogging();

            //HR Persistence
            services.AddHRPersistence(configurationManager);

            // HR Orchestration
            services.AddHROrchestration();

            // HR Orchestration Port & Adapters
            services.AddScoped<IHROrchestrationPort, HROrchestrationAdapter>();

            // HR Policies
            services.AddScoped<IEmployeeOnboardingPolicy, OnboardEmployeePolicy>();

            // HR features / services
            services.TryAddScoped<IEmployeeOnboardingService, EmployeeOnboardingService>();

            // HR Messaging
            services.AddSingleton<ServiceBusSender>(provider =>
            {
                var client = provider.GetRequiredService<ServiceBusClient>();

                return client.CreateSender("user-resolution-requested");
            });

            return services;
        }
    }
}