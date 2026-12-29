using DataArc.Orchestrator;

using Demo.Application.Domain.Finance.Repositories;
using Demo.Application.Features.Finance.UseCases.EmployeeOnboarding.Orchestration.Input;
using Demo.Application.Features.Finance.UseCases.EmployeeOnboarding.Orchestration.Output;

namespace Demo.Orchestration.Finance.UseCases.EmployeeOnboarding.Orchestrators
{

    public class PayrollRecordResolutionOrchestrator(IFinanceRepository financeRepository) : Orchestrator<PayrollRecordResolutiontInput, PayRollRecordResolutionOutput>
    {
        public override async Task<PayRollRecordResolutionOutput> ExecuteAsync(PayrollRecordResolutiontInput input, PayRollRecordResolutionOutput output)
        {
            var payrollRecord = await financeRepository.GetPayRollRecordByEmployeeIdAsync(input.EmployeeId);

            if (payrollRecord == null)
                return new();

            return new PayRollRecordResolutionOutput()
            {
                AnnualSalay = payrollRecord.AnnualSalay,
                CurrencyCode = payrollRecord.CurrencyCode,
                IsActive = payrollRecord.IsActive,
                EmployeeId = payrollRecord.EmployeeId,
            };
        }
    }
}