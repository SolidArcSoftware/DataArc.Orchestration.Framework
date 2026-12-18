using Azure.Messaging.ServiceBus;
using Demo.Application.Features.Identity.UserImports.Services;
using Demo.Application.Features.Identity.UserResolution.Services;
using Demo.Modules.Identity.Adapters;
using Demo.Modules.Identity.Messaging;
using Demo.Modules.Identity.UserImports;
using Demo.Modules.Identity.UserResolution;
using Demo.Orchestration.Identity;
using Demo.Orchestration.Identity.Ports;
using Demo.Persistence.Identity;
using Microsoft.Extensions.Azure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Demo.Modules.Identity
{
    public static class AuthModuleRegistration
    {
        public static IServiceCollection AddAuthModule(
            this IServiceCollection services,
            ConfigurationManager configurationManager)
        {
            // Auth Persistence
            services.AddIdentityPersistence(configurationManager);

            // Auth Orchestration
            services.AddAuthOrchestration();

            // Auth Orchestration Port & Adapters
            services.AddScoped<IAuthOrchestrationPort, AuthOrchestrationAdapter>();

            // Auth Policies

            // Auth Messaging
            services.AddAzureClients(clientBuilder =>
            {
                // Sender
                clientBuilder.AddClient<ServiceBusSender, ServiceBusClientOptions>(
                    (_, _, provider) => provider
                        .GetRequiredService<ServiceBusClient>()
                        .CreateSender("employee-onboarding-response"))
                    .WithName("employee-onboarding-response");
            
                // Receiver
                clientBuilder.AddClient<ServiceBusReceiver, ServiceBusClientOptions>(
                    (_, _, provider) => provider
                        .GetRequiredService<ServiceBusClient>()
                        .CreateReceiver(
                            "user-resolution-requested",
                            "identity"))
                    .WithName("identity");
            
                // Processor
                clientBuilder.AddClient<ServiceBusProcessor, ServiceBusClientOptions>(
                    (_, _, provider) => provider
                        .GetRequiredService<ServiceBusClient>()
                        .CreateProcessor(
                            "user-resolution-requested",
                            "identity",
                            new ServiceBusProcessorOptions
                            {
                                AutoCompleteMessages = false,
                                MaxConcurrentCalls = 1
                            }))
                    .WithName("identity");
            });

            services.AddHostedService<UserResolutionMessageListener>();

            // Auth Services
            services.TryAddScoped<IUserImportsService, UserImportsService>();
            services.TryAddScoped<IUserResolutionService, UserResolutionService>();

            return services;
        }
    }
}