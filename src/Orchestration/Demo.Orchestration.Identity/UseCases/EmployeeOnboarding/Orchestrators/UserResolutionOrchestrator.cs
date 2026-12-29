using DataArc.Orchestrator;

using Demo.Application.Domain.Identity.Repositories;
using Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Orchestration.Input;
using Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Orchestration.Ouput;

namespace Demo.Orchestration.Identity.UseCases.EmployeeOnboarding.Orchestrators
{
    public sealed class UserResolutionOrchestrator(IIDentityRepository repository) : Orchestrator<UserResolutionInput, UserResolutionOutput>
    {
        public override async Task<UserResolutionOutput> ExecuteAsync(
            UserResolutionInput input,
            UserResolutionOutput output)
        {
            var user = await repository.GetUserByUserName(input.UserName);

            if (user is null)
                return output;

            output.UserId = user.UserId;
            output.UserName = user.UserName;
            output.EmailAddress = user.EmailAddress;

            return output;
        }
    }
}