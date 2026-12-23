using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using Demo.Application.Features.Identity;
using Demo.Application.Features.Identity.UseCases.UserImports.Services;
using Demo.Infrastructure.Identity;
using Demo.Orchestration.Identity;

namespace Demo.Modules.Identity
{
    public static class IdentityModuleRegistration
    {
        public static IServiceCollection AddIdentityModule(
            this IServiceCollection services,
            ConfigurationManager configurationManager)
        {
            // Identity Features
            services.AddIdentityFeatures();

            // Identity Persistence
            services.AddIdentityInfrastructure(configurationManager);

            // Identity Orchestration
            services.AddIdentityOrchestration();

            //// Auth Messaging
            //services.AddAzureClients(clientBuilder =>
            //{
            //    // Sender
            //    clientBuilder.AddClient<ServiceBusSender, ServiceBusClientOptions>(
            //        (_, _, provider) => provider
            //            .GetRequiredService<ServiceBusClient>()
            //            .CreateSender("employee-onboarding-response"))
            //        .WithName("employee-onboarding-response");
            
            //    // Receiver
            //    clientBuilder.AddClient<ServiceBusReceiver, ServiceBusClientOptions>(
            //        (_, _, provider) => provider
            //            .GetRequiredService<ServiceBusClient>()
            //            .CreateReceiver(
            //                "user-resolution-requested",
            //                "identity"))
            //        .WithName("identity");
            
            //    // Processor
            //    clientBuilder.AddClient<ServiceBusProcessor, ServiceBusClientOptions>(
            //        (_, _, provider) => provider
            //            .GetRequiredService<ServiceBusClient>()
            //            .CreateProcessor(
            //                "user-resolution-requested",
            //                "identity",
            //                new ServiceBusProcessorOptions
            //                {
            //                    AutoCompleteMessages = false,
            //                    MaxConcurrentCalls = 1
            //                }))
            //        .WithName("identity");
            //});

            //services.AddHostedService<UserResolutionMessageListener>();

            // Auth Services
            //services.TryAddScoped<IUserImportsService, UserImportsService>();
            //services.TryAddScoped<IUserResolutionService, UserResolutionService>();

            return services;
        }
    }
}