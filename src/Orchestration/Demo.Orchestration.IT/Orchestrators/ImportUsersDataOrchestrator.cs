using Microsoft.EntityFrameworkCore;

using DataArc.EntityFrameworkCore;
using DataArc.Orchestrator;
using Demo.Orchestration.IT.Orchestrators.Input;
using Demo.Orchestration.IT.Orchestrators.Output;
using Demo.Persistence.DbContexts;
using Demo.Persistence.Utils;
using Demo.Persistence.IT.DbContexts;

namespace Demo.Orchestration.IT.Orchestrators
{
    public sealed class ImportUsersDataOrchestrator
        : Orchestrator<ImportUsersInput, ImportUsersOutput>
    {
        private readonly IDbContextFactory<AuthDbContext> _authDbContextFactory;

        public ImportUsersDataOrchestrator(
            IDbContextFactory<ItDbContext> authDbContextFactory)
        {
            _authDbContextFactory = authDbContextFactory;
        }

        public override async Task<ImportUsersOutput> ExecuteAsync(
            ImportUsersInput input,
            ImportUsersOutput output)
        {
            await using var dbContext =
                await _authDbContextFactory.CreateDbContextAsync();

            var importData = SeedDataGenerator
                .GenerateIdentityUserSeedData(input.ImportCountCount);

            await dbContext.AddBulkAsync(
                importData,
                input.ImportBatchSize);

            output.TotalRecordsProcessed = importData.Count;

            return output;
        }
    }
}