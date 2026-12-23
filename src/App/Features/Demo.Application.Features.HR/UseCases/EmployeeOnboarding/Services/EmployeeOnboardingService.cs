using DataArc.Observer;

using Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.Policies;
using Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.Policies.Contexts;
using Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.ValueObjects;

using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Dtos;
using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Orchestration.Input;
using Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Ports;

namespace Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Services
{
    internal sealed class EmployeeOnboardingService : IEmployeeOnboardingService
    {
        private readonly IEmployeeOnboardingOrchestrationPort _employeeOnboardingOrchestrationPort;
        private readonly IEmployeeOnboardingPolicy _employeeOnboardingPolicy;
        private readonly IObservableEventHandler _observableEventHandler;

        public EmployeeOnboardingService(
            IEmployeeOnboardingOrchestrationPort employeeOnboardingOrchestrationPort,
            IObservableEventHandler observableEventHandler,
            IEmployeeOnboardingPolicy employeeOnboardingPolicy)
        {
            _employeeOnboardingOrchestrationPort = employeeOnboardingOrchestrationPort;
            _observableEventHandler = observableEventHandler;
            _employeeOnboardingPolicy = employeeOnboardingPolicy;
        }

        public async Task<EmployeeOnboardingResponseDto> OnboardEmployeeAsync(EmployeeOnboardingRequestDto request)
        {
            var preparedEmployee =
                await _employeeOnboardingOrchestrationPort.PrepareEmployeeOnboardingAsync(
                    new EmployeeOnboardingPreparationInput
                    {
                        UserName = request.UserName,
                    });

            var policyContext =
               new EmployeeOnboardingPolicyContext(
                   new EmployeeOnboardingValueObject(
                       status: preparedEmployee.OnBoardingStatus,
                       employeeExists: preparedEmployee.EmployeeExists,
                       hasDepartment: preparedEmployee.HasDepartment));
                       
            var policyResult = _employeeOnboardingPolicy.Apply(policyContext);

            await _observableEventHandler.DispatchAsync(policyResult.DomainEvents);

            if (!policyResult.IsSuccess)
            {
                return new EmployeeOnboardingResponseDto
                {
                    FailureReason = policyResult.Message
                };
            }

            /*
             * The domain policy has approved the onboarding use case.
             *
             * Assemble the execution instruction from the resolved Identity
             * data, request data and approved workflow values, then hand it
             * to the orchestration layer for coordinated persistence.
             *
             * The execution orchestrator performs no business-rule decisions;
             * it persists the supplied instruction across the participating
             * application boundaries.
             */
            var effectiveOnUtc = DateTimeOffset.UtcNow;

            var output =
                await _employeeOnboardingOrchestrationPort.OnboardEmployeeAsync(
                    new EmployeeOnboardingInput(
                        UserId: preparedEmployee.UserId,
                        EmailAddress: preparedEmployee.EmailAddress!,
                        AnnualSalary: request.AnnualSalary,
                        CurrencyCode: request.CurrencyCode,
                        Reason: request.Reason,
                        EmployeeOnboardingStatus: "Completed",
                        AccessLevel: "Standard",
                        AccessRequestStatus: "Requested",
                        OnboardingTaskName: "Complete employee onboarding",
                        OnboardingTaskStatus: "Created",
                        PayrollIsActive: true,
                        EffectiveOnUtc: effectiveOnUtc,
                        DueDateOnUtc: effectiveOnUtc.AddMonths(1)));
            /*
             * A normally returned orchestration output means the coordinated
             * persistence operation completed successfully. Technical or
             * persistence failures propagate as exceptions instead.
             */
            return new EmployeeOnboardingResponseDto
            {
                EmployeeId = output.EmployeeId,
                PayrollRecordId = output.PayrollRecordId
            };
        }
    }
}