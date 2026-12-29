using DataArc.Orchestrator;

using Demo.Application.Domain.Operations.Repositories;
using Demo.Application.Features.Operations.UseCases.EmployeeOnboarding.Orchestration.Input;
using Demo.Application.Features.Operations.UseCases.EmployeeOnboarding.Orchestration.Output;

namespace Demo.Orchestration.Operations.UseCases.EmployeeOnboarding.Orchestrators
{
    public class OnboardingTaskResolutionOrchestrator(IOperationsRepository operationsRepository) : Orchestrator<OnboardingTaskResolutiontInput, OnboardingTaskResolutionOutput>
    {
        public override async Task<OnboardingTaskResolutionOutput> ExecuteAsync(OnboardingTaskResolutiontInput input, OnboardingTaskResolutionOutput output)
        {
            var onboardingTask = await operationsRepository.GetOnbardingTaskByEmployeeIdAsync(input.EmployeeId);

            if (onboardingTask == null)
                return new();

            return new OnboardingTaskResolutionOutput()
            {
                CompletedOnUtc = onboardingTask.CompletedOnUtc,
                CreatedOnUtc = onboardingTask.CreatedOnUtc,
                DueDateUtc = onboardingTask.DueDateUtc,
                TaskName = onboardingTask.TaskName,
                EmployeeId = input.EmployeeId,
                TaskStatus = onboardingTask.TaskStatus,
            };
        }
    }
}