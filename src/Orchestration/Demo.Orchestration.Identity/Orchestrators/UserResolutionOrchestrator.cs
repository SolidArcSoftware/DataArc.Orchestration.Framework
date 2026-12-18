using Azure.Messaging.ServiceBus;
using DataArc.Orchestrator;

using Demo.Orchestration.Identity.Orchestrators.Input;
using Demo.Orchestration.Identity.Orchestrators.Output;

namespace Demo.Orchestration.Identity.Orchestrators
{
    public sealed class UserResolutionOrchestrator
        : Orchestrator<UserResolutionInput, UserResolutionOutput>
    {
        private readonly ServiceBusSender _sender;

        public UserResolutionOrchestrator(ServiceBusSender sender)
        {
            _sender = sender;
        }

        public override async Task<UserResolutionOutput> ExecuteAsync(
            UserResolutionInput input,
            UserResolutionOutput output)
        {
            var message = new ServiceBusMessage(
                BinaryData.FromObjectAsJson(input))
            {
                MessageId = Guid.NewGuid().ToString(),
                ContentType = "application/json",
                Subject = "UserResolutionCompleted"
            };

            await _sender.SendMessageAsync(
                message,
                CancellationToken.None);

            return output;
        }
    }
}