using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using Demo.Infrastructure.HR.Messaging;

namespace Demo.Orchestration.HR.UseCases.EmployeeOnboarding.Messaging
{
    internal sealed class EmployeeOnboardingResponseListener
        : IHostedService, IAsyncDisposable
    {
        private readonly ServiceBusProcessor _processor;
        private readonly HROrchestrationRequestReply _requestReply;
        private readonly ILogger<EmployeeOnboardingResponseListener> _logger;

        public EmployeeOnboardingResponseListener(
            ServiceBusClient client,
            HROrchestrationRequestReply requestReply,
            ILogger<EmployeeOnboardingResponseListener> logger)
        {
            _requestReply = requestReply;
            _logger = logger;

            _processor = client.CreateProcessor(
                "employee-onboarding-response",
                new ServiceBusProcessorOptions
                {
                    AutoCompleteMessages = false
                });
        }

        public async Task StartAsync(
            CancellationToken cancellationToken)
        {
            _processor.ProcessMessageAsync += ProcessMessageAsync;
            _processor.ProcessErrorAsync += ProcessErrorAsync;

            await _processor.StartProcessingAsync(cancellationToken);
        }

        public async Task StopAsync(
            CancellationToken cancellationToken)
        {
            await _processor.StopProcessingAsync(cancellationToken);

            _processor.ProcessMessageAsync -= ProcessMessageAsync;
            _processor.ProcessErrorAsync -= ProcessErrorAsync;
        }

        private async Task ProcessMessageAsync(
            ProcessMessageEventArgs args)
        {
            if (_requestReply.TryReceive(args.Message))
            {
                await args.CompleteMessageAsync(
                    args.Message,
                    args.CancellationToken);

                return;
            }

            await args.DeadLetterMessageAsync(
                args.Message,
                "UnmatchedResponse",
                "No pending orchestration request was found.",
                args.CancellationToken);
        }

        private Task ProcessErrorAsync(ProcessErrorEventArgs args)
        {
            _logger.LogError(
                args.Exception,
                "Orchestration response processing failed.");

            return Task.CompletedTask;
        }

        public ValueTask DisposeAsync() => _processor.DisposeAsync();
    }
}