using Demo.Application.Domain.Identity.UseCases.EmployeeOnboarding.ValueObjects;

namespace Demo.Application.Domain.Identity.UseCases.EmployeeOnboarding.Policies.Contexts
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