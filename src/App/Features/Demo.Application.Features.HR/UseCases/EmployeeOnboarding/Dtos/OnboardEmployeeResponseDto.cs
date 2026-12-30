namespace Demo.Application.Features.HR.UseCases.EmployeeOnboarding.Dtos
{
    public sealed class OnboardEmployeeResponseDto
    {
        public int EmployeeId { get; set; }
        public int EmployeeDepartmentId { get; set; }
        public int PayrollRecordId { get; set; }
        public int AccessRequestId { get; set; }
        public int OnboardingTaskId { get; set; }
        public string? FailureReason { get; set; }
    }
}