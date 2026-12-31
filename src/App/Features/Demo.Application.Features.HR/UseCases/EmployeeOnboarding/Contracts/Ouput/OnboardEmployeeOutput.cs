using DataArc.Orchestrator;

namespace Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Contracts.Ouput
{
    public sealed class OnboardEmployeeOutput : IOrchestratorOutput
    {
        public int EmployeeId { get; set; }
        public int EmployeeDepartmentId { get; set; }
        public int PayrollRecordId { get; set; }
        public int AccessRequestId { get; set; }
        public int OnboardingTaskId { get; set; }
    }
}