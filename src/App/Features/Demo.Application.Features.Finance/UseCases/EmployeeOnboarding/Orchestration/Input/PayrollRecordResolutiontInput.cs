using DataArc.Orchestrator;

namespace Demo.Application.Features.Finance.UseCases.EmployeeOnboarding.Orchestration.Input
{
    public class PayrollRecordResolutiontInput : IOrchestratorInput
    {
        public int EmployeeId { get; set; }
    }
}