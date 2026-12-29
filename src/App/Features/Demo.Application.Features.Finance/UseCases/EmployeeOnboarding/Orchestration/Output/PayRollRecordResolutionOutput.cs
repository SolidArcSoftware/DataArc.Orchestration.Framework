using DataArc.Orchestrator;

namespace Demo.Application.Features.Finance.UseCases.EmployeeOnboarding.Orchestration.Output
{
    public class PayRollRecordResolutionOutput : IOrchestratorOutput
    {
        public int EmployeeId { get; set; }
        public decimal AnnualSalay { get; set; }
        public string CurrencyCode { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}