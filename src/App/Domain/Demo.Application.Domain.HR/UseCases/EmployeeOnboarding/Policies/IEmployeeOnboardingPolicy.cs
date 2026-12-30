using Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.Policies.Contexts;
using Demo.Application.Domain.SharedKernel;

namespace Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.Policies
{
    public interface IEmployeeOnboardingPolicy : IPolicy<OnboardEmployeePolicyContext>
    {

    }
}
