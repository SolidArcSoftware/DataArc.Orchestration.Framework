using Microsoft.EntityFrameworkCore;

using Demo.Application.Domain.IT.Repositories;
using Demo.Infrastructure.IT.Persistence.DbContexts;
using Demo.Application.Domain.IT.Entities;

namespace Demo.Infrastructure.IT.Persistence.Repositories
{
    internal class ITRepository : IITRepository
    {
        private readonly IDbContextFactory<ItDbContext> _itDbContextFactory;

        public ITRepository(IDbContextFactory<ItDbContext> itDbContextFactory)
        {
            _itDbContextFactory = itDbContextFactory;
        }

        public async Task<AccessRequestsDomainEntity> GetEmployeeAccessRequestByEmployeeIdAsync(int employeeId)
        {
            var itDbContext = await _itDbContextFactory.CreateDbContextAsync();
            var accessRequest = 
                await itDbContext.AccessRequest!.Where(ar => ar.EmployeeId == employeeId).FirstOrDefaultAsync();

            if (accessRequest == null)
                return new();

            return new AccessRequestsDomainEntity()
            {
                AccessLevel = accessRequest.AccessLevel,
                EmailAddress = accessRequest.EmailAddress,
                CompletedOnUTC = accessRequest.CompletedOnUtc,
                EmployeeId = accessRequest.EmployeeId,
                RequestedOnUTC = accessRequest.RequestedOnUtc,
                RequestStatus = accessRequest.RequestStatus,
            };
        }
    }
}