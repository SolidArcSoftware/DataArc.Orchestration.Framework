using Microsoft.EntityFrameworkCore;
using DataArc.Orchestrator;

using Demo.Orchestration.Identity.Orchestrators.Output;
using Demo.Orchestration.Identity.Orchestrators.Input;
using Demo.Persistence.Identity.DbContextst;

namespace Demo.Orchestration.Identity.Orchestrators
{
    public sealed class ImportUsersDataOrchestrator
        : Orchestrator<ImportUsersInput, ImportUsersOutput>
    {
        private readonly IDbContextFactory<AuthDbContext> _authDbContextFactory;

        public ImportUsersDataOrchestrator(
            IDbContextFactory<AuthDbContext> authDbContextFactory)
        {
            _authDbContextFactory = authDbContextFactory;
        }

        public override async Task<ImportUsersOutput> ExecuteAsync(
            ImportUsersInput input,
            ImportUsersOutput output)
        {
            //await using var dbContext =
            //    await _authDbContextFactory.CreateDbContextAsync();

            //var importData = SeedDataGenerator
            //    .GenerateIdentityUserSeedData(input.ImportCountCount);

            //await dbContext.AddBulkAsync(
            //    importData,
            //    input.ImportBatchSize);

            //output.TotalRecordsProcessed = importData.Count;

            return output;
        }
    }
}