namespace Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Dtos
{
    public sealed class OnboardEmployeeResponseDto
    {
        public string? FailureReason { get; set; }
        public int EmployeeId { get; set; }
        public int PayrollRecordId { get; set; }
    }
}