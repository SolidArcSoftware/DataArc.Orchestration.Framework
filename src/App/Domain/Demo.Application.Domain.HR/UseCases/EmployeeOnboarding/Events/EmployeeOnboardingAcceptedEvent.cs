using Demo.Application.Domain.SharedKernel.Events;

namespace Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.Events
{
    public record class EmployeeOnboardingAcceptedEvent(string? Reason) : IDomainEvent;
}