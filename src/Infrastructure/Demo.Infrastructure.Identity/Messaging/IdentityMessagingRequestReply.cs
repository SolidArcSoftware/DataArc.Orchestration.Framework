using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Configuration;
using System.Collections.Concurrent;

namespace Demo.Infrastructure.Identity.Messaging
{
    public sealed class IdentityMessagingRequestReply
    {
        private readonly string _replyTo;
        private static readonly TimeSpan _timeout = TimeSpan.FromSeconds(15);
        private readonly ConcurrentDictionary<string, TaskCompletionSource<ServiceBusReceivedMessage>> _pendingRequests = new();

        public IdentityMessagingRequestReply(IConfiguration configuration)
        {
            _replyTo = configuration["HRMessaging:ResponseQueue"]
                ?? throw new InvalidOperationException(
                    "HR messaging response queue is not configured.");
        }

        public async Task<TOutput> RequestAsync<TOutput>(
            ServiceBusSender sender,
            object input,
            CancellationToken cancellationToken = default)
            where TOutput : class
        {
            var correlationId = Guid.NewGuid().ToString();

            var completionSource =
                new TaskCompletionSource<ServiceBusReceivedMessage>(
                    TaskCreationOptions.RunContinuationsAsynchronously);

            if (!_pendingRequests.TryAdd(correlationId, completionSource))
            {
                throw new InvalidOperationException(
                    "Could not register orchestration request.");
            }

            try
            {
                var message = new ServiceBusMessage(BinaryData.FromObjectAsJson(input))
                {
                    MessageId = Guid.NewGuid().ToString(),
                    CorrelationId = correlationId,
                    ContentType = "application/json",
                    ReplyTo = _replyTo
                };

                await sender.SendMessageAsync(message, cancellationToken);

                var response = await completionSource.Task.WaitAsync(_timeout, cancellationToken);
                return response.Body.ToObjectFromJson<TOutput>()
                    ?? throw new InvalidOperationException(
                        "The orchestration response was empty.");
            }
            finally
            {
                _pendingRequests.TryRemove(
                    correlationId,
                    out _);
            }
        }

        public bool TryReceive(ServiceBusReceivedMessage message)
        {
            var correlationId = message.CorrelationId;

            if (string.IsNullOrWhiteSpace(correlationId))
                return false;

            return _pendingRequests.TryGetValue(correlationId, out var completionSource) && completionSource.TrySetResult(message);
        }
    }
}