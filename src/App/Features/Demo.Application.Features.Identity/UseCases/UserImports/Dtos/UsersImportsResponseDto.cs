namespace Demo.Application.Features.Identity.UseCases.UserImports.Dtos
{
    public class UsersImportsResponseDto
    {
        public int TotalRecordsProcessed { get; set; }
        public List<string>? Errors { get; set; }
    }
}
