namespace Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Dtos
{
    public sealed class EmployeeOnboardingResponseDto
    {
        public string? FailureReason { get; set; }
        public int EmployeeId { get; set; }
        public int PayrollRecordId { get; set; }
    }
}