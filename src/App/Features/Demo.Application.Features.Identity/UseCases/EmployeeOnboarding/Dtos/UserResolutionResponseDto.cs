namespace Demo.Application.Features.Identity.UseCases.EmployeeOnboarding.Dtos
{
    public class UserResolutionResponseDto
    {
        public int UserId { get; set; }
        public string EmailAddress { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
    }
}
