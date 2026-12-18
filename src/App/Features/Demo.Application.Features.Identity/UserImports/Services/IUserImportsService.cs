using Demo.Application.Features.Identity.UserImports.Dtos;

namespace Demo.Application.Features.Identity.UserImports.Services
{
    public interface IUserImportsService
    {
        Task<ImportUsersResponseDto> ImportUserData();
    }
}