using DataArc.Observer;

using Demo.Application.Domain.Identity.UseCases.EmployeeOnboarding.Policies;
using Demo.Application.Domain.Identity.UseCases.EmployeeOnboarding.Policies.Contexts;
using Demo.Application.Domain.Identity.UseCases.EmployeeOnboarding.ValueObjects;
using Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Dtos;
using Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Orchestration.Input;
using Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Ports;

namespace Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Services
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
            /*
             * Gather the persisted state required to evaluate the
             * employee onboarding policy.
             *
             * The preparation orchestration discovers facts across the
             * participating persistence boundaries. It does not decide
             * whether the onboarding request is allowed.
             */
            var preparedEmployee =
                await _employeeOnboardingOrchestrationPort.PrepareEmployeeOnboardingAsync(
                    new EmployeeOnboardingPreparationInput
                    {
                        UserName = request.UserName,
                    });
            /*
             * Translate the prepared persistence state into the rich
             * domain value used by the onboarding policy.
             *
             * The policy owns the business decision. The service only
             * coordinates the prepared state, policy evaluation and
             * subsequent orchestration.
             */
            //var policyContext =
            //    new EmployeeOnboardingPolicyContext(
            //        new EmployeeOnboardingValueObject(
            //            preparedEmployee.OnBoardingStatus,
            //            preparedEmployee.UserExists,
            //            preparedEmployee.EmployeeExists,
            //            preparedEmployee.HasDepartment,
            //            preparedEmployee.PayrollRecordExists,
            //            preparedEmployee.AccessRequestExists,
            //            preparedEmployee.OnboardingTaskExists));

            var policyContext =
              new EmployeeOnboardingPolicyContext(
                  new EmployeeOnboardingValueObject(userExists: preparedEmployee.UserExists));

            var policyResult = _employeeOnboardingPolicy.Apply(policyContext);

            /*
             * Publish the domain events produced by the policy decision.
             *
             * Observers record the decision through logs, traces and metrics,
             * while the PolicyResult remains the source of the response
             * returned to the caller.
             */
            await _observableEventHandler
                .DispatchAsync(policyResult.DomainEvents);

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