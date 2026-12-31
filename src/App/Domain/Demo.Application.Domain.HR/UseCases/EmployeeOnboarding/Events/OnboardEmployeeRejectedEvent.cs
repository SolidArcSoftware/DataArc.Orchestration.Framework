using Demo.Application.Domain.SharedKernel;

namespace Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.Events
{
    public record OnboardEmployeeRejectedEvent(string? Reason) : IDomainEvent;
}