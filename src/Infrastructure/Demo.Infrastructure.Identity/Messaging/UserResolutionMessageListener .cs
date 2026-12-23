using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Azure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using System.Text.Json;
using Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Services;

namespace Demo.Infrastructure.Identity.Messaging
{
    internal sealed class UserResolutionMessageListener : IHostedService
    {
        private readonly ServiceBusProcessor _processor;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<UserResolutionMessageListener> _logger;

        public UserResolutionMessageListener(
            IAzureClientFactory<ServiceBusProcessor> processorFactory,
            IServiceScopeFactory scopeFactory,
            ILogger<UserResolutionMessageListener> logger)
        {
            _processor = processorFactory.CreateClient("identity");
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _processor.ProcessMessageAsync += ProcessMessageAsync;
            _processor.ProcessErrorAsync += ProcessErrorAsync;

            await _processor.StartProcessingAsync(cancellationToken);
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            await _processor.StopProcessingAsync(cancellationToken);

            _processor.ProcessMessageAsync -= ProcessMessageAsync;
            _processor.ProcessErrorAsync -= ProcessErrorAsync;
        }

        private async Task ProcessMessageAsync(ProcessMessageEventArgs args)
        {
            using var document = JsonDocument.Parse(
                args.Message.Body.ToString());

            var userName = document.RootElement
                .GetProperty("UserName")
                .GetString();

            if (string.IsNullOrWhiteSpace(userName))
                throw new InvalidOperationException("UserName is required.");

            await using var scope = _scopeFactory.CreateAsyncScope();

            var service = scope.ServiceProvider
                .GetRequiredService<IUserResolutionService>();

             await service.ResolveUserAsync(
                userName,
                args.CancellationToken);

            await args.CompleteMessageAsync(
                args.Message,
                args.CancellationToken);
        }

        private Task ProcessErrorAsync(ProcessErrorEventArgs args)
        {
            _logger.LogError(
                args.Exception,
                "Identity message processing failed.");

            return Task.CompletedTask;
        }
    }
}