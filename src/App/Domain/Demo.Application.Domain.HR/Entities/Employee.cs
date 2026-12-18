namespace Demo.Application.Domain.HR.Entities
{
    public class EmployeeDomainModel
    {
        public int EmployeeId { get; set; }
        public string OnBoardingStatus { get; set; } = string.Empty;
        public bool IsArchived { get; set; }
    }
}