using DataArc.Orchestrator;
using Demo.Application.Domain.HR.Repositories;

public sealed class EmployeeResolutionOrchestrator(
    IHRRepository repository)
    : Orchestrator<EmployeeResolutionInput, EmployeeResolutionOutput>
{
    public override async Task<EmployeeResolutionOutput> ExecuteAsync(
        EmployeeResolutionInput input,
        EmployeeResolutionOutput output)
    {
        var employee = await repository.GetEmployeeByUserId(input.UserId);

        output.EmployeeExists = employee is not null;

        // Populate employee state.

        return output;
    }
}