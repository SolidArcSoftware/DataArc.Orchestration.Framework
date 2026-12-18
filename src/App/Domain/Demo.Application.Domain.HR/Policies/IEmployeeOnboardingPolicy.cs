using Demo.Application.Domain.HR.Policies.Contexts;
using Demo.Application.Domain.SharedKernel.Policies;

namespace Demo.Application.Domain.HR.Policies
{
    public interface IEmployeeOnboardingPolicy : IPolicy<OnboardEmployeePolicyContext>
    {

    }
}