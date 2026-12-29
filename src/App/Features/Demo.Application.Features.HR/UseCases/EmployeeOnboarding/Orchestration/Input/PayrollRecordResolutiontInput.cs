using DataArc.Orchestrator;

namespace Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Orchestration.Input
{
    public class PayrollRecordResolutiontInput : IOrchestratorInput
    {
        public int EmployeeId { get; set; }
    }
}