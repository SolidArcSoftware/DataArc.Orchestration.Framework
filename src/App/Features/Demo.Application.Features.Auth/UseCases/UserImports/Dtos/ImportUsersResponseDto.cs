namespace Demo.Application.Features.Auth.UseCases.UserImports.Dtos
{
    public class ImportUsersResponseDto
    {
        public int TotalRecordsProcessed { get; set; }
        public List<string>? Errors { get; set; }
    }
}
