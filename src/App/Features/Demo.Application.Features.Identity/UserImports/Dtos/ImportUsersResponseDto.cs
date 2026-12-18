namespace Demo.Application.Features.Identity.UserImports.Dtos
{
    public class ImportUsersResponseDto
    {
        public int TotalRecordsProcessed { get; set; }
        public List<string>? Errors { get; set; }
    }
}
