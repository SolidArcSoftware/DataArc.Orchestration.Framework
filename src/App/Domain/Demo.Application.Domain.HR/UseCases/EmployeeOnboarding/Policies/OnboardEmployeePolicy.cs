using Demo.Application.Domain.SharedKernel;

using Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.Events;
using Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.Policies.Contexts;

namespace Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.Policies
{
    public class OnboardEmployeePolicy : IEmployeeOnboardingPolicy
    {
        public PolicyResult Apply(OnboardEmployeePolicyContext context)
        {
            if (context == null || context.Employee == null)
            {
                throw new InvalidOperationException(
                    "Onboarding policy context was null");
            }

            if (!context.Employee.UserExists)
            {
                return PolicyResult.Fail(
                    "Employee onboarding cannot be completed because the selected identity user could not be found.",
                    new OnboardEmployeeRejectedEvent(
                        "The selected identity user could not be found"));
            }

            if (context.Employee.IsOnboarded)
            {
                return PolicyResult.Fail(
                    "Employee onboarding cannot be completed because the employee has already been onboarded.",
                    new OnboardEmployeeRejectedEvent(
                        "The employee has already been onboarded"));
            }

            if (context.Employee.EmployeeExists)
            {
                return PolicyResult.Fail(
                    "Employee onboarding cannot be completed because an employee already exists for the selected identity user.",
                    new OnboardEmployeeRejectedEvent(
                        "An employee already exists for the selected identity user"));
            }

            if (context.Employee.HasExistingOnboardingRecords)
            {
                return PolicyResult.Fail(
                    "Employee onboarding cannot be completed because onboarding records already exist.",
                    new OnboardEmployeeRejectedEvent(
                        "Existing employee onboarding records were found"));
            }

            return PolicyResult.Success(
                new OnboardEmployeeAcceptedEvent(
                    "Employee onboarding policy accepted the request."));
        }
    }
}