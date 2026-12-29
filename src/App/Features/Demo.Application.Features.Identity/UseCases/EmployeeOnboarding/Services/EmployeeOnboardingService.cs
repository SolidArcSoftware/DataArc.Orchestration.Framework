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
            throw new NotImplementedException();
        }
    }
}