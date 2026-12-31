using Microsoft.EntityFrameworkCore;
using DataArc.EntityFrameworkCore;
using DataArc.Orchestrator;

using Demo.Persistence.Auth.DBContexts;

using Demo.Persistence.Auth.Utils;

using Demo.Application.Features.Auth.UseCases.UserImports.Contracts.Input;
using Demo.Application.Features.Auth.UseCases.UserImports.Contracts.Output;


namespace Demo.Orchestration.Auth.UseCases.UserImports.Orchestrators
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