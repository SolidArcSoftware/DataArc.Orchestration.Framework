using Demo.Application.Domain.SharedKernel;

namespace Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.Events
{
    public record class OnboardEmployeeAcceptedEvent(string? Reason) : IDomainEvent;
}