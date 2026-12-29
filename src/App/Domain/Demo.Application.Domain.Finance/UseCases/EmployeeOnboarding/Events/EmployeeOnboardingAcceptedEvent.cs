using Demo.Application.Domain.SharedKernel.Events;

namespace Demo.Application.Domain.Finance.UseCases.EmployeeOnboarding.Events
{
    public record class EmployeeOnboardingAcceptedEvent(string? Reason) : IDomainEvent;
}