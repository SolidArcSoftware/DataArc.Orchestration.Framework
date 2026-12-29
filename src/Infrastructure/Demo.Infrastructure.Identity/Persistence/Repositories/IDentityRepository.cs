using Microsoft.EntityFrameworkCore;

using Demo.Application.Domain.Identity.Entities;
using Demo.Application.Domain.Identity.Repositories;
using Demo.Infrastructure.Identity.Persistence.DbContexts;

namespace Demo.Infrastructure.Identity.Persistence.Repositories
{
    internal class IDentityRepository : IIDentityRepository
    {
        private readonly IDbContextFactory<AuthDbContext> _authDbContextFactory;

        public IDentityRepository(IDbContextFactory<AuthDbContext> authDbContextFactory)
        {
            _authDbContextFactory = authDbContextFactory;
        }

        public async Task<UserDomainEntity> GetUserByUserName(string UserName)
        {
            using var authDbContext = await _authDbContextFactory.CreateDbContextAsync();

            var user = await authDbContext.Users
                .AsNoTracking()
                .Where(user =>
                    user.UserName == UserName)
                .Select(user => new
                {
                    user.Id,
                    user.UserName,
                    user.Email
                })
                .FirstOrDefaultAsync();

            if (user == null)
                return new();

            return new UserDomainEntity()
            {
                UserId = user.Id,
                EmailAddress = user.Email,
                UserName = user.UserName,
            };
        }
    }
}