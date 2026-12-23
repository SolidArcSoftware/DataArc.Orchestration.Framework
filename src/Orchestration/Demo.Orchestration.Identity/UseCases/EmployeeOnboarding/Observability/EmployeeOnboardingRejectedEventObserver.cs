using DataArc.Observer;

using Microsoft.Extensions.Logging;
using System.Diagnostics;

using Demo.Orchestration.Identity.UseCases.EmployeeOnboarding.Observability.Telemetry;
using Demo.Application.Domain.Identity.UseCases.EmployeeOnboarding.Events;

namespace Demo.Orchestration.Identity.UseCases.EmployeeOnboarding.Observability
{
    public sealed class EmployeeOnboardingRejectedEventObserver
        : IEventObserver<EmployeeOnboardingRejectedEvent>
    {
        private readonly ILogger<EmployeeOnboardingRejectedEventObserver> _logger;

        public EmployeeOnboardingRejectedEventObserver(
            ILogger<EmployeeOnboardingRejectedEventObserver> logger)
        {
            _logger = logger;
        }

        public Task HandleAsync(EmployeeOnboardingRejectedEvent evt)
        {
            using var activity =
                EmployeeOnboardingTelemetry.ActivitySource.StartActivity(
                    "HR Employee Onboarding Policy Rejected",
                    ActivityKind.Internal);

            activity?.SetTag(
                "hr.employee_onboarding.policy.result",
                "rejected");

            activity?.SetTag(
                "hr.employee_onboarding.policy.reason",
                evt.Reason);

            EmployeeOnboardingTelemetry.OnboardingPolicyRejected.Add(
                1,
                new KeyValuePair<string, object?>(
                    "result",
                    "rejected"));

            _logger.LogWarning(
                "Employee onboarding policy rejected the request. Reason: {Reason}",
                evt.Reason);

            return Task.CompletedTask;
        }
    }
}