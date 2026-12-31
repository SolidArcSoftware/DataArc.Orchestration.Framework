using Demo.Application.Features.Auth.UseCases.UserImports.Dtos;

namespace Demo.Application.Features.Auth.UseCases.UserImports.Services
{
    public interface IUserImportsService
    {
        Task<ImportUsersResponseDto> ImportUserData();
    }
}