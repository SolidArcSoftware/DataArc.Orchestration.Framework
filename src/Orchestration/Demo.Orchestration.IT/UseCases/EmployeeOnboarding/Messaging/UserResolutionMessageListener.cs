using Azure.Messaging.ServiceBus;
using System.Text.Json;

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using Demo.Application.Domain.Identity.Repositories;

namespace Demo.Orchestration.Identity.UseCases.EmployeeOnboarding.Messaging
{
    internal sealed class UserResolutionMessageListener
        : IHostedService, IAsyncDisposable
    {
        private readonly ServiceBusProcessor _processor;
        private readonly ServiceBusSender _responseSender;
        private readonly IIDentityRepository _repository;
        private readonly ILogger<UserResolutionMessageListener> _logger;

        public UserResolutionMessageListener(
            ServiceBusClient client,
            ServiceBusSender responseSender,
            IIDentityRepository repository,
            ILogger<UserResolutionMessageListener> logger)
        {
            _responseSender = responseSender;
            _repository = repository;
            _logger = logger;

            _processor = client.CreateProcessor(
                "user-resolution-requested",
                "identity",
                new ServiceBusProcessorOptions
                {
                    AutoCompleteMessages = false
                });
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

            var user = await _repository.GetUserByUserName(userName);

            var output = new
            {
                UserExists = user is not null,
                UserId = user is null ? default : user.UserId,
                UserName = user?.UserName,
                EmailAddress = user?.EmailAddress
            };

            var response = new ServiceBusMessage(
                BinaryData.FromObjectAsJson(output))
            {
                MessageId = Guid.NewGuid().ToString(),
                CorrelationId = args.Message.CorrelationId,
                ContentType = "application/json"
            };

            await _responseSender.SendMessageAsync(
                response,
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

        public ValueTask DisposeAsync() => _processor.DisposeAsync();
    }
}