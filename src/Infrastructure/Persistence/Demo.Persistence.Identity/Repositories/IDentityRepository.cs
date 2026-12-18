using Microsoft.EntityFrameworkCore;

using Demo.Application.Domain.Identity.Entities;
using Demo.Application.Domain.Identity.Repositories;
using Demo.Persistence.Identity.DbContextst;

namespace Demo.Persistence.Identity.Repositories
{
    internal class IDentityRepository : IIDentityRepository
    {
        private readonly IDbContextFactory<AuthDbContext> _authDbContextFactory;

        public IDentityRepository(IDbContextFactory<AuthDbContext> authDbContextFactory)
        {
            _authDbContextFactory = authDbContextFactory;
        }

        public async Task<UserDomainEntity> GetUserByNormalizedEmail(string normalizedEmail)
        {
            await using var authDbContext = await _authDbContextFactory.CreateDbContextAsync();

            var user = await authDbContext.Users
                .AsNoTracking()
                .Where(user =>
                    user.Email == normalizedEmail)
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