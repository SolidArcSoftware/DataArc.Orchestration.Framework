using DataArc.Observer;

using Microsoft.Extensions.Logging;
using System.Diagnostics;

using Demo.Orchestration.Identity.UseCases.EmployeeOnboarding.Observability.Telemetry;
using Demo.Application.Domain.Identity.UseCases.EmployeeOnboarding.Events;

namespace Demo.Orchestration.Identity.UseCases.EmployeeOnboarding.Observability
{
    public sealed class EmployeeOnboardingAcceptedEventObserver
        : IEventObserver<EmployeeOnboardingAcceptedEvent>
    {
        private readonly ILogger<EmployeeOnboardingAcceptedEventObserver> _logger;

        public EmployeeOnboardingAcceptedEventObserver(
            ILogger<EmployeeOnboardingAcceptedEventObserver> logger)
        {
            _logger = logger;
        }

        public Task HandleAsync(EmployeeOnboardingAcceptedEvent evt)
        {
            using var activity =
                EmployeeOnboardingTelemetry.ActivitySource.StartActivity(
                    "HR Employee Onboarding Policy Accepted",
                    ActivityKind.Internal);

            activity?.SetTag(
                "hr.employee_onboarding.policy.result",
                "accepted");

            activity?.SetTag(
                "hr.employee_onboarding.policy.reason",
                evt.Reason);

            EmployeeOnboardingTelemetry.OnboardingPolicyAccepted.Add(
                1,
                new KeyValuePair<string, object?>(
                    "result",
                    "accepted"));

            _logger.LogInformation(
                "Employee onboarding policy accepted the request. Reason: {Reason}",
                evt.Reason);

            return Task.CompletedTask;
        }
    }
}