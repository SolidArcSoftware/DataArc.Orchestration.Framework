using Demo.Application.Domain.Finance.UseCases.EmployeeOnboarding.ValueObjects;

namespace Demo.Application.Domain.Finance.UseCases.EmployeeOnboarding.Policies.Contexts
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