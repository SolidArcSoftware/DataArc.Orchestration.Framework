using Demo.Application.Domain.SharedKernel.Policies;
using Demo.Application.Domain.Identity.UseCases.EmployeeOnboarding.Policies.Contexts;
using Demo.Application.Domain.Identity.UseCases.EmployeeOnboarding.Events;

namespace Demo.Application.Domain.Identity.UseCases.EmployeeOnboarding.Policies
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

            if (!context.Employee.UserExists)
            {
                return PolicyResult.Fail(
                    "Employee onboarding cannot be completed because the selected identity user could not be found.",
                    new EmployeeOnboardingRejectedEvent(
                        "The selected identity user could not be found"));
            }

            //    if (context.Employee.IsOnboarded)
            //    {
            //        return PolicyResult.Fail(
            //            "Employee onboarding cannot be completed because the employee has already been onboarded.",
            //            new EmployeeOnboardingRejectedEvent(
            //                "The employee has already been onboarded"));
            //    }

            //    if (context.Employee.EmployeeExists)
            //    {
            //        return PolicyResult.Fail(
            //            "Employee onboarding cannot be completed because an employee already exists for the selected identity user.",
            //            new EmployeeOnboardingRejectedEvent(
            //                "An employee already exists for the selected identity user"));
            //    }

            //    if (context.Employee.HasExistingOnboardingRecords)
            //    {
            //        return PolicyResult.Fail(
            //            "Employee onboarding cannot be completed because onboarding records already exist.",
            //            new EmployeeOnboardingRejectedEvent(
            //                "Existing employee onboarding records were found"));
            //    }

            return PolicyResult.Success(
                new EmployeeOnboardingAcceptedEvent(
                    "Employee onboarding policy accepted the request."));
        }
    }
}