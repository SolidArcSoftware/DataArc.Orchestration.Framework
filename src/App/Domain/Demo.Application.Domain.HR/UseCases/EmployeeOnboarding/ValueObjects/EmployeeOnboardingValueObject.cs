namespace Demo.Application.Domain.HR.UseCases.EmployeeOnboarding.ValueObjects
{
    public sealed class EmployeeOnboardingValueObject
    {
        public string? Status { get; }
        public bool EmployeeExists { get; }
        public bool HasDepartment { get; }

        public bool IsOnboarded =>
            string.Equals(
                Status,
                "Completed",
                StringComparison.OrdinalIgnoreCase);

        public EmployeeOnboardingValueObject(
            string? status,
            bool employeeExists,
            bool hasDepartment)
        {
            Status = status;
            EmployeeExists = employeeExists;
            HasDepartment = hasDepartment;
        }
    }
}