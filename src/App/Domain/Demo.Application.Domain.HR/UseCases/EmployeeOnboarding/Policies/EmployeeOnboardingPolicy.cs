using Demo.Application.Domain.SharedKernel.Policies;
using Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.Events;
using Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.Policies.Contexts;

namespace Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.Policies
{
    public class EmployeeOnboardingPolicy : IEmployeeOnboardingPolicy
    {
        public PolicyResult Apply(EmployeeOnboardingPolicyContext context)
        {
            if (context == null || context.Employee == null)
            {
                throw new InvalidOperationException(
                    "Onboarding policy context was null");
            }

            if (context.Employee.IsOnboarded)
            {
                return PolicyResult.Fail(
                    "Employee onboarding cannot be completed because the employee has already been onboarded.",
                    new EmployeeOnboardingRejectedEvent(
                        "The employee has already been onboarded"));
            }

            if (context.Employee.EmployeeExists)
            {
                return PolicyResult.Fail(
                    "Employee onboarding cannot be completed because an employee already exists for the selected identity user.",
                    new EmployeeOnboardingRejectedEvent(
                        "An employee already exists for the selected identity user"));
            }

            return PolicyResult.Success(
                new EmployeeOnboardingAcceptedEvent(
                    "Employee onboarding policy accepted the request."));
        }
    }
}