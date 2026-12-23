using Demo.Application.Domain.Identity.UseCases.EmployeeOnboarding.Policies.Contexts;
using Demo.Application.Domain.SharedKernel.Policies;

namespace Demo.Application.Domain.Identity.UseCases.EmployeeOnboarding.Policies
{
    public interface IEmployeeOnboardingPolicy : IPolicy<EmployeeOnboardingPolicyContext>
    {

    }
}