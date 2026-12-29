using DataArc.Orchestrator;

using Demo.Application.Domain.IT.Repositories;
using Demo.Application.Features.IT.UseCases.EmployeeOnboarding.Orchestration.Input;
using Demo.Application.Features.IT.UseCases.EmployeeOnboarding.Orchestration.Output;

namespace Demo.Orchestration.Identity.UseCases.EmployeeOnboarding.Orchestrators
{
    public sealed class AccessRequestResolutionOrchestrator(IITRepository repository) : Orchestrator<AccessResolutionRequerstInput, AccessResolutionRequestOutput>
    {
        public override async Task<AccessResolutionRequestOutput> ExecuteAsync(
            AccessResolutionRequerstInput input,
            AccessResolutionRequestOutput output)
        {
            var employee = await repository.GetEmployeeAccessRequestByEmployeeIdAsync(input.EmployeeId);

            if (employee is null)
                return output;

            output.AccessLevel = employee.AccessLevel;
            output.RequestedOnUTC = employee.RequestedOnUTC;
            output.CompletedOnUTC = employee.CompletedOnUTC;
            output.EmailAddress = employee.EmailAddress;
            output.RequestStatus = employee.RequestStatus;
            output.EmployeeId = employee.EmployeeId;

            return output;
        }
    }
}