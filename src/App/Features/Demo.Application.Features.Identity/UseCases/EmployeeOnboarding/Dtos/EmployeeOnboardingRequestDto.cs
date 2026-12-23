namespace Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Dtos
{
    public sealed class EmployeeOnboardingRequestDto
    {
        public string UserName { get; set; } = string.Empty;

        public decimal AnnualSalary { get; set; }

        public string CurrencyCode { get; set; } = string.Empty;

        public string Reason { get; set; } = string.Empty;
    }
}