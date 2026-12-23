using Demo.Application.Features.Identity.UseCases.UserImports.Dtos;

namespace Demo.Application.Features.Identity.UseCases.UserImports.Services
{
    public interface IUserImportsService
    {
        Task<UsersImportsResponseDto> ImportUserData();
    }
}