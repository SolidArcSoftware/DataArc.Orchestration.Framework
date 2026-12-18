using Demo.Application.Features.IT.UserImports.Dtos;

namespace Demo.Application.Features.IT.UserImports.Services
{
    public interface IUserImportsService
    {
        Task<ImportUsersResponseDto> ImportUserData();
    }
}