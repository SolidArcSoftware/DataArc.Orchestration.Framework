using Demo.Application.Domain.Identity.Entities;

namespace Demo.Application.Domain.Identity.Repositories
{
    public interface IIDentityRepository
    {
        Task<UserDomainEntity> GetUserByUserName(string UserName);
    }
}