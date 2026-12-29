using DataArc.Orchestrator;

using Microsoft.EntityFrameworkCore;
using DataArc.EntityFrameworkCore;

using Demo.Application.Features.Identity.UseCases.UserImports.Orchestration.Input;
using Demo.Application.Features.Identity.UseCases.UserImports.Orchestration.Output;
using Demo.Infrastructure.Identity.Persistence.Seeding;
using Demo.Infrastructure.Identity.Persistence.DbContexts;


namespace Demo.Orchestration.Identity.UseCases.UserImports.Orchestrators
{
    public sealed class ImportUsersDataOrchestrator
        : Orchestrator<UserImportsInput, UserImportsOutput>
    {
        private readonly IDbContextFactory<AuthDbContext> _authDbContextFactory;

        public ImportUsersDataOrchestrator(
            IDbContextFactory<AuthDbContext> authDbContextFactory)
        {
            _authDbContextFactory = authDbContextFactory;
        }

        public override async Task<UserImportsOutput> ExecuteAsync(
            UserImportsInput input,
            UserImportsOutput output)
        {
            try
            {
                await using var dbContext = await _authDbContextFactory.CreateDbContextAsync();

                var importData = SeedDataGenerator
                    .GenerateIdentityUserSeedData(input.ImportCountCount);

                await dbContext.AddBulkAsync(
                    importData,
                    input.ImportBatchSize);

                output.TotalRecordsProcessed = importData.Count;

                return output;
            }
            catch
            {
                throw;
            }
        }
    }
}