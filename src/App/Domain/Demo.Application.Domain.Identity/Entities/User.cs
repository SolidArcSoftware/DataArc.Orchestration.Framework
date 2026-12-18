namespace Demo.Application.Domain.Identity.Entities
{
    public class UserDomainEntity
    {
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string? EmailAddress { get; set; }
    }
}