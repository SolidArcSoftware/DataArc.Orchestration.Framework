using Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.Policies.Contexts;
using Demo.Application.Domain.SharedKernel.Policies;

namespace Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.Policies
{
    public interface IEmployeeOnboardingPolicy : IPolicy<EmployeeOnboardingPolicyContext>
    {

    }
}