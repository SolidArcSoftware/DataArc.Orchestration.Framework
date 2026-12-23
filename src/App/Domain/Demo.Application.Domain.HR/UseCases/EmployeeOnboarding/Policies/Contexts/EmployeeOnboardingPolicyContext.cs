using Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.ValueObjects;

namespace Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.Policies.Contexts
{
    public sealed class EmployeeOnboardingPolicyContext
    {
        public EmployeeOnboardingValueObject Employee { get; }

        public EmployeeOnboardingPolicyContext(
            EmployeeOnboardingValueObject employee)
        {
            Employee = employee;
        }
    }
}