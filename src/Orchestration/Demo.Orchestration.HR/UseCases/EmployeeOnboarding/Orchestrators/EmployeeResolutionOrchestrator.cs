using DataArc.Orchestrator;

using Demo.Application.Domain.HR.Repositories;
using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Orchestration.Input;
using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Orchestration.Ouput;

public sealed class EmployeeResolutionOrchestrator(
    IHRRepository repository)
    : Orchestrator<EmployeeResolutionInput, EmployeeResolutionOutput>
{
    public override async Task<EmployeeResolutionOutput> ExecuteAsync(
        EmployeeResolutionInput input,
        EmployeeResolutionOutput output)
    {
        var employee = await repository.GetEmployeeByUserId(input.UserId);

        if (employee is null)
            return new();

        output.EmployeeId = employee.EmployeeId;
        output.IsArchived = employee.IsArchived;
        output.OnBoardingStatus = employee.OnBoardingStatus;

        return output;
    }
}