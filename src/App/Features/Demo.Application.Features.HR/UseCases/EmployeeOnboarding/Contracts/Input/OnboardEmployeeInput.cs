using DataArc.Orchestrator;

namespace Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Contracts.Input
{
    public sealed record OnboardEmployeeInput(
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