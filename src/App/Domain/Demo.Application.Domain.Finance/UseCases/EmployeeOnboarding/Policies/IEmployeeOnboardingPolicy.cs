using Demo.Application.Domain.Finance.UseCases.EmployeeOnboarding.Policies.Contexts;
using Demo.Application.Domain.SharedKernel.Policies;

namespace Demo.Application.Domain.Finance.UseCases.EmployeeOnboarding.Policies
{
    public interface IEmployeeOnboardingPolicy : IPolicy<EmployeeOnboardingPolicyContext>
    {

    }
}