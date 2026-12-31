using Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.ValueObjects;

namespace Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.Policies.Contexts
{
    public sealed class OnboardEmployeePolicyContext
    {
        public OnBoardEmployeeValueObject Employee { get; }

        public OnboardEmployeePolicyContext(
            OnBoardEmployeeValueObject employee)
        {
            Employee = employee;
        }
    }
}