using DataArc.Orchestrator;

namespace Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Orchestration.Input
{
    public sealed record EmployeeOnboardingInput(
       int UserId,
       string EmailAddress,
       decimal AnnualSalary,
       string CurrencyCode,
       string Reason,
       string EmployeeOnboardingStatus,
       string AccessLevel,
       string AccessRequestStatus,
       string OnboardingTaskName,
       string OnboardingTaskStatus,
       bool PayrollIsActive,
       DateTimeOffset EffectiveOnUtc,
       DateTimeOffset DueDateOnUtc
        ) : IOrchestratorInput;
}