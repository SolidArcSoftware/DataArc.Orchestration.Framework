using Azure.Messaging.ServiceBus;
using DataArc.Orchestrator;

namespace Demo.Orchestration.Identity.Orchestrators.Input
{
    public class UserResolutionInput : IOrchestratorInput
    {
        public string UserName { get; set; } = string.Empty;
    }
}
